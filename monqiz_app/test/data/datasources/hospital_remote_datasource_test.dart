import 'dart:convert';
import 'dart:typed_data';

import 'package:dio/dio.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';
import 'package:monqiz_app/core/network/api_endpoints.dart';
import 'package:monqiz_app/core/network/dio_client.dart';
import 'package:monqiz_app/core/storage/token_storage.dart';
import 'package:monqiz_app/data/datasources/remote/hospital_remote_datasource.dart';

class MockTokenStorage extends Mock implements TokenStorage {}

class FakeHttpClientAdapter implements HttpClientAdapter {
  RequestOptions? lastRequest;
  ResponseBody Function(RequestOptions options)? handler;

  @override
  Future<ResponseBody> fetch(
    RequestOptions options,
    Stream<Uint8List>? requestStream,
    Future<void>? cancelFuture,
  ) async {
    lastRequest = options;
    return handler!(options);
  }

  @override
  void close({bool force = false}) {}
}

ResponseBody _jsonResponse(Object? body, {int statusCode = 200}) {
  return ResponseBody.fromString(
    jsonEncode(body),
    statusCode,
    headers: {
      Headers.contentTypeHeader: [Headers.jsonContentType],
    },
  );
}

void main() {
  late FakeHttpClientAdapter adapter;
  late MockTokenStorage mockTokenStorage;
  late DioClient dioClient;
  late HospitalRemoteDataSource dataSource;

  final hospital1Json = {
    'id': '11111111-1111-1111-1111-111111111111',
    'name': 'Cairo Specialized Hospital',
    'phoneNumber': '0223456789',
    'locationUrl': 'https://maps.google.com/?q=30.04,31.23',
    'email': 'info@cairohospital.eg',
    'address': {
      'id': 'aaaa1111-1111-1111-1111-111111111111',
      'city': 'Nasr City',
      'governorate': 'القاهرة',
    },
  };

  final hospital2Json = {
    'id': '22222222-2222-2222-2222-222222222222',
    'name': 'Alexandria Medical Center',
    'phoneNumber': '034567890',
    'locationUrl': 'https://maps.google.com/?q=31.20,29.91',
    'email': 'contact@alexmed.eg',
    'address': {
      'id': 'bbbb2222-2222-2222-2222-222222222222',
      'city': 'Smouha',
      'governorate': 'الإسكندرية',
    },
  };

  setUp(() {
    adapter = FakeHttpClientAdapter();
    mockTokenStorage = MockTokenStorage();
    when(() => mockTokenStorage.getToken()).thenAnswer((_) async => 'fake-jwt');

    final dio = Dio(BaseOptions(baseUrl: 'https://api.example.test/api'));
    dio.httpClientAdapter = adapter;

    dioClient = DioClient(dio: dio, tokenStorage: mockTokenStorage);
    dataSource = HospitalRemoteDataSource(dioClient: dioClient);
  });

  group('HospitalRemoteDataSource.getHospitals', () {
    test('parses envelope with dates list including nested address', () async {
      adapter.handler = (_) => _jsonResponse({
            'data': {
              'pageIndex': 1,
              'pageSize': 10,
              'totalCount': 2,
              'dates': [hospital1Json, 'invalid-non-map', hospital2Json],
            },
            'message': 'Hospitals have been successfully retrieved.',
          });

      final result = await dataSource.getHospitals();

      expect(adapter.lastRequest?.path, ApiEndpoints.hospitals);
      expect(result, hasLength(2));
      expect(result[0].id, '11111111-1111-1111-1111-111111111111');
      expect(result[0].name, 'Cairo Specialized Hospital');
      expect(result[0].phoneNumber, '0223456789');
      expect(result[0].locationUrl, 'https://maps.google.com/?q=30.04,31.23');
      expect(result[0].email, 'info@cairohospital.eg');
      expect(result[0].address.id, 'aaaa1111-1111-1111-1111-111111111111');
      expect(result[0].address.city, 'Nasr City');
      expect(result[0].address.governorate, 'القاهرة');
      expect(result[1].name, 'Alexandria Medical Center');
    });

    test('falls back defensively to items, data list, and bare list', () async {
      adapter.handler = (_) => _jsonResponse({
            'data': {'items': [hospital1Json]},
          });
      expect((await dataSource.getHospitals()).single.id, hospital1Json['id']);

      adapter.handler = (_) => _jsonResponse({
            'data': {'data': [hospital2Json]},
          });
      expect((await dataSource.getHospitals()).single.id, hospital2Json['id']);

      adapter.handler = (_) => _jsonResponse({
            'data': [hospital1Json],
          });
      expect((await dataSource.getHospitals()).single.id, hospital1Json['id']);

      adapter.handler = (_) => _jsonResponse([hospital2Json]);
      expect((await dataSource.getHospitals()).single.id, hospital2Json['id']);
    });

    test('sends governorate when provided and omits when null, empty, or الكل', () async {
      adapter.handler = (_) => _jsonResponse({
            'data': {'dates': []},
          });

      await dataSource.getHospitals(governorate: 'القاهرة');
      expect(adapter.lastRequest?.queryParameters['governorate'], 'القاهرة');
      expect(adapter.lastRequest?.queryParameters['pageIndex'], 1);

      await dataSource.getHospitals(governorate: null);
      expect(adapter.lastRequest?.queryParameters.containsKey('governorate'), isFalse);
      expect(adapter.lastRequest?.queryParameters['pageIndex'], 1);

      await dataSource.getHospitals(governorate: '');
      expect(adapter.lastRequest?.queryParameters.containsKey('governorate'), isFalse);

      await dataSource.getHospitals(governorate: 'الكل');
      expect(adapter.lastRequest?.queryParameters.containsKey('governorate'), isFalse);
    });

    test('filters by query client-side, case-insensitive', () async {
      adapter.handler = (_) => _jsonResponse({
            'data': {
              'dates': [hospital1Json, hospital2Json],
            },
          });

      final filtered = await dataSource.getHospitals(query: '  cairo ');
      expect(filtered, hasLength(1));
      expect(filtered.single.name, 'Cairo Specialized Hospital');

      final unfiltered = await dataSource.getHospitals(query: '   ');
      expect(unfiltered, hasLength(2));
    });

    test('propagates DioException on server error instead of returning empty list', () async {
      adapter.handler = (_) => _jsonResponse(
            {'message': 'Internal server error'},
            statusCode: 500,
          );

      await expectLater(
        () => dataSource.getHospitals(),
        throwsA(isA<DioException>()),
      );
    });
  });

  group('HospitalRemoteDataSource.getHospitalById', () {
    test('unwraps data envelope and parses hospital model', () async {
      adapter.handler = (_) => _jsonResponse({
            'data': hospital1Json,
            'message': 'Success',
          });

      final result = await dataSource.getHospitalById('11111111-1111-1111-1111-111111111111');

      expect(
        adapter.lastRequest?.path,
        ApiEndpoints.hospitalById('11111111-1111-1111-1111-111111111111'),
      );
      expect(result.id, '11111111-1111-1111-1111-111111111111');
      expect(result.name, 'Cairo Specialized Hospital');
      expect(result.address.city, 'Nasr City');
    });

    test('parses bare hospital map when not wrapped in data envelope', () async {
      adapter.handler = (_) => _jsonResponse(hospital2Json);

      final result = await dataSource.getHospitalById('22222222-2222-2222-2222-222222222222');
      expect(result.id, '22222222-2222-2222-2222-222222222222');
      expect(result.name, 'Alexandria Medical Center');
    });

    test('propagates DioException on 404', () async {
      adapter.handler = (_) => _jsonResponse(
            {'message': 'Hospital not found'},
            statusCode: 404,
          );

      await expectLater(
        () => dataSource.getHospitalById('missing-id'),
        throwsA(isA<DioException>()),
      );
    });
  });
}
