import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../auth/auth_service.dart';

const _baseUrl = 'http://10.0.2.2:5000'; // Android emulator → host machine

Dio createDio(AuthService auth) {
  final dio = Dio(BaseOptions(
    baseUrl: _baseUrl,
    connectTimeout: const Duration(seconds: 10),
    receiveTimeout: const Duration(seconds: 30),
    headers: {'Content-Type': 'application/json'},
  ));

  dio.interceptors.add(InterceptorsWrapper(
    onRequest: (options, handler) async {
      final token = await auth.getAccessToken();
      if (token != null) {
        options.headers['Authorization'] = 'Bearer $token';
      }
      return handler.next(options);
    },
    onError: (error, handler) {
      // 401 → trigger re-login
      return handler.next(error);
    },
  ));

  return dio;
}

final dioProvider = Provider<Dio>((ref) {
  final auth = ref.watch(authServiceProvider);
  return createDio(auth);
});
