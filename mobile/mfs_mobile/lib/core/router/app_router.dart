import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../features/auth/presentation/login_screen.dart';
import '../../features/dashboard/dashboard_screen.dart';
import '../../features/members/presentation/members_screen.dart';
import '../../features/loans/presentation/loans_screen.dart';
import '../../features/collections/presentation/collections_screen.dart';
import '../../features/savings/presentation/savings_screen.dart';

final appRouterProvider = Provider<GoRouter>((ref) {
  return GoRouter(
    initialLocation: '/login',
    routes: [
      GoRoute(
        path: '/login',
        builder: (ctx, state) => const LoginScreen(),
      ),
      GoRoute(
        path: '/dashboard',
        builder: (ctx, state) => const DashboardScreen(),
        routes: [
          GoRoute(
            path: 'members',
            builder: (ctx, state) => const MembersScreen(),
          ),
          GoRoute(
            path: 'loans',
            builder: (ctx, state) => const LoansScreen(),
          ),
          GoRoute(
            path: 'collections',
            builder: (ctx, state) => const CollectionsScreen(),
          ),
          GoRoute(
            path: 'savings',
            builder: (ctx, state) => const SavingsScreen(),
          ),
        ],
      ),
    ],
  );
});
