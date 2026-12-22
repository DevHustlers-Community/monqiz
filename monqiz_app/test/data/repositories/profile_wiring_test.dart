import 'dart:convert';
import 'dart:io';
import 'dart:typed_data';

import 'package:dio/dio.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';
import 'package:monqiz_app/core/error/result.dart';
import 'package:monqiz_app/core/network/api_endpoints.dart';
import 'package:monqiz_app/core/network/dio_client.dart';
import 'package:monqiz_app/core/storage/token_storage.dart';
import 'package:monqiz_app/data/datasources/remote/address_remote_datasource.dart';
import 'package:monqiz_app/data/datasources/remote/auth_remote_datasource.dart';
import 'package:monqiz_app/data/repositories/profile_repository_impl.dart';
import 'package:monqiz_app/domain/entities/enums.dart';
import 'package:monqiz_app/domain/entities/user_entity.dart';
import 'package:monqiz_app/domain/repositories/profile_repository.dart';
import 'package:monqiz_app/presentation/cubits/profile/profile_cubit.dart';
import 'package:monqiz_app/presentation/cubits/profile/profile_state.dart';
import 'package:monqiz_app/presentation/screens/profile/profile_screen.dart';

class MockTokenStorage extends Mock implements TokenStorage {}

class MockProfileRepository extends Mock implements ProfileRepository {}

class FakeHttpClientAdapter implements HttpClientAdapter {
  final List<RequestOptions> requests = [];
  ResponseBody Function(RequestOptions options)? handler;

  @override
  Future<ResponseBody> fetch(
    RequestOptions options,
    Stream<Uint8List>? requestStream,
    Future<void>? cancelFuture,
  ) async {
    if (requestStream != null) {
      await requestStream.drain<void>();
    }
    requests.add(options);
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
  late AuthRemoteDataSource authDataSource;
  late AddressRemoteDataSource addressDataSource;
  late ProfileRepositoryImpl repository;

  final bareProfileJson = {
    'id': 'user-guid-1',
    'firstName': 'سارة',
    'lastName': 'أحمد',
    'fullName': 'سارة أحمد',
    'email': 'sara@example.com',
    'phoneNumber': '01012345678',
    'pictureUrl': '/uploads/profile-pictures/sara.jpg',
    'birthDate': '1999-05-14T00:00:00',
    'lastDonationDate': '2026-01-10T00:00:00',
    'gender': 0, // Female = 0
    'bloodType': 5, // AB- = 5
    'status': 2, // Active = 2
    'addresses': [
      {
        'id': 'addr-1',
        'city': 'مدينة نصر',
        'governorate': 'القاهرة',
      },
    ],
  };

  setUp(() {
    adapter = FakeHttpClientAdapter();
    mockTokenStorage = MockTokenStorage();
    when(() => mockTokenStorage.getToken()).thenAnswer((_) async => 'jwt-token');

    final dio = Dio(BaseOptions(baseUrl: 'https://api.example.test/api'));
    dio.httpClientAdapter = adapter;

    dioClient = DioClient(dio: dio, tokenStorage: mockTokenStorage);
    authDataSource = AuthRemoteDataSource(
      dioClient: dioClient,
      tokenStorage: mockTokenStorage,
    );
    addressDataSource = AddressRemoteDataSource(dioClient: dioClient);
    repository = ProfileRepositoryImpl(
      authDataSource: authDataSource,
      addressDataSource: addressDataSource,
    );
  });

  group('Gender backend int mapping', () {
    test('maps female=0 and male=1 in both directions', () {
      expect(Gender.female.toBackendInt(), 0);
      expect(Gender.male.toBackendInt(), 1);
      expect(Gender.fromValue(0), Gender.female);
      expect(Gender.fromValue(1), Gender.male);
    });
  });

  group('AuthRemoteDataSource & ProfileRepositoryImpl profile wiring', () {
    test('getCurrentUser parses bare profile object with numeric enums and addresses', () async {
      adapter.handler = (_) => _jsonResponse(bareProfileJson);

      final result = await repository.getProfile();

      expect(adapter.requests.single.path, ApiEndpoints.userProfile);
      expect(result.isSuccess, isTrue);
      final user = result.dataOrNull!;
      expect(user.id, 'user-guid-1');
      expect(user.firstName, 'سارة');
      expect(user.lastName, 'أحمد');
      expect(user.gender, Gender.female);
      expect(user.bloodType, BloodType.abNegative);
      expect(user.status, UserStatus.active);
      expect(user.pictureUrl, '/uploads/profile-pictures/sara.jpg');
      expect(user.preferredAddresses, hasLength(1));
      expect(user.preferredAddresses.first.id, 'addr-1');
      expect(user.preferredAddresses.first.city, 'مدينة نصر');
    });

    test('updateProfile sends exact body shape and re-fetches profile', () async {
      var callCount = 0;
      adapter.handler = (options) {
        callCount++;
        if (options.method == 'PUT') {
          return _jsonResponse({'message': 'Profile updated successfully.'});
        }
        return _jsonResponse(bareProfileJson);
      };

      final result = await repository.updateProfile(
        firstName: 'سارة',
        lastName: 'أحمد',
        phoneNumber: '01012345678',
        bloodType: BloodType.abNegative,
        birthDate: DateTime(1999, 5, 14),
        lastDonationDate: DateTime(2026, 1, 10),
        status: UserStatus.active,
        gender: Gender.female,
      );

      expect(result.isSuccess, isTrue);
      expect(callCount, 2);
      expect(adapter.requests[0].method, 'PUT');
      expect(adapter.requests[0].path, ApiEndpoints.userProfile);
      expect(adapter.requests[0].data, {
        'firstName': 'سارة',
        'lastName': 'أحمد',
        'phoneNumber': '01012345678',
        'birthDate': '1999-05-14',
        'lastDonationDate': '2026-01-10',
        'gender': 0,
        'bloodType': 5,
        'status': 2,
      });
      expect(adapter.requests[1].method, 'GET');
      expect(adapter.requests[1].path, ApiEndpoints.userProfile);
    });

    test('409 phone conflict surfaces readable message as failure', () async {
      adapter.handler = (_) => _jsonResponse(
            {'message': 'رقم الهاتف مسجل بالفعل لحساب آخر'},
            statusCode: 409,
          );

      final result = await repository.updateProfile(
        firstName: 'سارة',
        lastName: 'أحمد',
        phoneNumber: '01012345678',
        bloodType: BloodType.oPositive,
        birthDate: DateTime(1999, 5, 14),
        status: UserStatus.active,
        gender: Gender.female,
      );

      expect(result.isFailure, isTrue);
      expect(result.failureOrNull!.message, 'رقم الهاتف مسجل بالفعل لحساب آخر');
      expect(result.failureOrNull!.message.contains('DioException'), isFalse);
    });

    test('400 validation list surfaces errorMessage values as failure', () async {
      adapter.handler = (_) => _jsonResponse(
            [
              {'propertyName': 'FirstName', 'errorMessage': 'الاسم الأول مطلوب'},
              {'propertyName': 'LastName', 'errorMessage': 'الاسم الأخير طويل جداً'},
            ],
            statusCode: 400,
          );

      final result = await repository.updateProfile(
        firstName: '',
        lastName: 'أحمد',
        phoneNumber: '01012345678',
        bloodType: BloodType.oPositive,
        birthDate: DateTime(1999, 5, 14),
        status: UserStatus.active,
        gender: Gender.female,
      );

      expect(result.isFailure, isTrue);
      final message = result.failureOrNull!.message;
      expect(message, contains('الاسم الأول مطلوب'));
      expect(message, contains('الاسم الأخير طويل جداً'));
      expect(message.contains('DioException'), isFalse);
    });

    test('uploadProfilePicture reads pictureUrl and resolveProfilePictureUrl handles relative & absolute', () async {
      final tempFile = File('${Directory.systemTemp.path}/monqiz_test_avatar_${DateTime.now().millisecondsSinceEpoch}.jpg');
      await tempFile.writeAsBytes([0xFF, 0xD8, 0xFF]);
      addTearDown(() async {
        try {
          if (await tempFile.exists()) {
            await tempFile.delete();
          }
        } catch (_) {}
      });

      adapter.handler = (_) => _jsonResponse({
            'pictureUrl': '/uploads/profile-pictures/avatar-123.jpg',
          });

      final uploadResult = await repository.uploadProfilePicture(tempFile.path);
      expect(uploadResult.isSuccess, isTrue);
      expect(uploadResult.dataOrNull, '/uploads/profile-pictures/avatar-123.jpg');
      expect(adapter.requests.single.method, 'POST');
      expect(adapter.requests.single.path, ApiEndpoints.userProfilePicture);

      expect(
        resolveProfilePictureUrl(
          '/uploads/profile-pictures/avatar-123.jpg',
          apiBaseUrl: 'https://api.monqiz.org/api',
        ),
        'https://api.monqiz.org/uploads/profile-pictures/avatar-123.jpg',
      );
      expect(
        resolveProfilePictureUrl(
          'uploads/profile-pictures/avatar-123.jpg',
          apiBaseUrl: 'https://api.monqiz.org/api/',
        ),
        'https://api.monqiz.org/uploads/profile-pictures/avatar-123.jpg',
      );
      expect(
        resolveProfilePictureUrl('https://cdn.example.com/pic.png'),
        'https://cdn.example.com/pic.png',
      );
      expect(resolveProfilePictureUrl(null), isNull);
      expect(resolveProfilePictureUrl('   '), isNull);
    });

    test('updateDonationAddresses sends PUT with addressIds', () async {
      adapter.handler = (_) => _jsonResponse({'message': 'Updated'});

      final result = await repository.updateDonationAddresses(['addr-1', 'addr-2']);

      expect(result.isSuccess, isTrue);
      expect(adapter.requests.single.method, 'PUT');
      expect(adapter.requests.single.path, ApiEndpoints.userDonationAddresses);
      expect(adapter.requests.single.data, {
        'addressIds': ['addr-1', 'addr-2'],
      });
    });
  });

  group('ProfileCubit status transition guards', () {
    test('rejects status toggle for suspended account without calling repository', () async {
      final mockRepo = MockProfileRepository();
      final cubit = ProfileCubit(profileRepository: mockRepo);
      final suspendedUser = UserEntity(
        id: 'u1',
        firstName: 'أحمد',
        email: 'a@b.com',
        phoneNumber: '01000000000',
        birthDate: DateTime(1995, 1, 1),
        gender: Gender.male,
        bloodType: BloodType.aPositive,
        status: UserStatus.suspended,
      );
      when(() => mockRepo.getProfile()).thenAnswer((_) async => Result.success(suspendedUser));

      await cubit.loadProfile();
      await cubit.toggleAvailabilityStatus(false);

      expect(cubit.state, isA<ProfileLoaded>());
      verify(() => mockRepo.getProfile()).called(1);
      verifyNoMoreInteractions(mockRepo);
      await cubit.close();
    });

    test('rejects toggling inactive account to active without calling repository', () async {
      final mockRepo = MockProfileRepository();
      final cubit = ProfileCubit(profileRepository: mockRepo);
      final inactiveUser = UserEntity(
        id: 'u2',
        firstName: 'أحمد',
        email: 'a@b.com',
        phoneNumber: '01000000000',
        birthDate: DateTime(1995, 1, 1),
        gender: Gender.male,
        bloodType: BloodType.aPositive,
        status: UserStatus.inactive,
      );
      when(() => mockRepo.getProfile()).thenAnswer((_) async => Result.success(inactiveUser));

      await cubit.loadProfile();
      await cubit.toggleAvailabilityStatus(true);

      expect(cubit.state, isA<ProfileLoaded>());
      verify(() => mockRepo.getProfile()).called(1);
      verifyNoMoreInteractions(mockRepo);
      await cubit.close();
    });
  });
}
