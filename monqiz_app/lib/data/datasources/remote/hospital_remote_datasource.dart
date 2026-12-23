import '../../../core/network/api_endpoints.dart';
import '../../../core/network/dio_client.dart';
import '../../models/hospital_model.dart';
import '../hospital_datasource.dart';

class HospitalRemoteDataSource implements HospitalDataSource {
  final DioClient dioClient;

  HospitalRemoteDataSource({required this.dioClient});

  @override
  Future<List<HospitalModel>> getHospitals({
    String? query,
    String? governorate,
  }) async {
    final Map<String, dynamic> queryParameters = {
      'pageIndex': 1,
    };

    if (governorate != null && governorate.isNotEmpty && governorate != 'الكل') {
      queryParameters['governorate'] = governorate;
    }

    final response = await dioClient.dio.get(
      ApiEndpoints.hospitals,
      queryParameters: queryParameters,
    );

    final rawList = _extractHospitalList(response.data);

    var hospitals = rawList
        .whereType<Map>()
        .map((e) => HospitalModel.fromJson(Map<String, dynamic>.from(e)))
        .toList();

    final trimmedQuery = query?.trim();
    if (trimmedQuery != null && trimmedQuery.isNotEmpty) {
      final lowerQuery = trimmedQuery.toLowerCase();
      hospitals = hospitals
          .where((h) => h.name.toLowerCase().contains(lowerQuery))
          .toList();
    }

    return hospitals;
  }

  @override
  Future<HospitalModel> getHospitalById(String id) async {
    final response = await dioClient.dio.get(ApiEndpoints.hospitalById(id));
    final data = response.data;

    if (data is Map) {
      final inner = data['data'];
      if (inner is Map) {
        return HospitalModel.fromJson(Map<String, dynamic>.from(inner));
      }
      return HospitalModel.fromJson(Map<String, dynamic>.from(data));
    }

    throw const FormatException('Unexpected response format for hospital details');
  }

  List<dynamic> _extractHospitalList(dynamic data) {
    if (data is List) {
      return data;
    }
    if (data is Map) {
      final inner = data['data'];
      if (inner is Map) {
        if (inner['dates'] is List) {
          return inner['dates'] as List;
        }
        if (inner['items'] is List) {
          return inner['items'] as List;
        }
        if (inner['data'] is List) {
          return inner['data'] as List;
        }
      } else if (inner is List) {
        return inner;
      }
    }
    return const [];
  }
}
