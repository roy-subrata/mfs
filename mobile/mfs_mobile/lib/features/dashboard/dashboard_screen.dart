import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

class DashboardScreen extends StatelessWidget {
  const DashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final tiles = [
      _DashTile('Members', Icons.people, '/dashboard/members', const Color(0xFF1565C0)),
      _DashTile('Loans', Icons.monetization_on, '/dashboard/loans', const Color(0xFF2E7D32)),
      _DashTile('Collections', Icons.receipt_long, '/dashboard/collections', const Color(0xFF6A1B9A)),
      _DashTile('Savings', Icons.savings, '/dashboard/savings', const Color(0xFF00695C)),
    ];

    return Scaffold(
      appBar: AppBar(title: const Text('Dashboard')),
      body: Padding(
        padding: const EdgeInsets.all(16),
        child: GridView.count(
          crossAxisCount: 2,
          crossAxisSpacing: 12,
          mainAxisSpacing: 12,
          children: tiles.map((t) => _DashCard(tile: t)).toList(),
        ),
      ),
    );
  }
}

class _DashTile {
  final String label;
  final IconData icon;
  final String route;
  final Color color;
  const _DashTile(this.label, this.icon, this.route, this.color);
}

class _DashCard extends StatelessWidget {
  const _DashCard({required this.tile});
  final _DashTile tile;

  @override
  Widget build(BuildContext context) {
    return Card(
      color: tile.color,
      child: InkWell(
        borderRadius: BorderRadius.circular(12),
        onTap: () => context.go(tile.route),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(tile.icon, size: 48, color: Colors.white),
            const SizedBox(height: 8),
            Text(tile.label,
                style: const TextStyle(
                    color: Colors.white,
                    fontSize: 16,
                    fontWeight: FontWeight.bold)),
          ],
        ),
      ),
    );
  }
}
