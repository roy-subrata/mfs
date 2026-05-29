import 'package:flutter_appauth/flutter_appauth.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

const _keycloakBaseUrl = 'http://10.0.2.2:8080/realms/mfs'; // Android emulator
const _clientId = 'mfs-mobile';
const _redirectUri = 'com.mfs.mobile://callback';

class AuthService {
  final FlutterAppAuth _appAuth = const FlutterAppAuth();
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  static const _accessTokenKey = 'access_token';
  static const _refreshTokenKey = 'refresh_token';

  Future<bool> login() async {
    try {
      final result = await _appAuth.authorizeAndExchangeCode(
        AuthorizationTokenRequest(
          _clientId,
          _redirectUri,
          issuer: _keycloakBaseUrl,
          scopes: ['openid', 'profile', 'email', 'roles'],
        ),
      );
      if (result == null) return false;
      await _storage.write(key: _accessTokenKey, value: result.accessToken);
      await _storage.write(key: _refreshTokenKey, value: result.refreshToken);
      return true;
    } catch (_) {
      return false;
    }
  }

  Future<String?> getAccessToken() async {
    final token = await _storage.read(key: _accessTokenKey);
    return token;
  }

  Future<void> logout() async {
    await _storage.deleteAll();
  }
}

final authServiceProvider = Provider<AuthService>((ref) => AuthService());
