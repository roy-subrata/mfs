import 'package:flutter/material.dart';

class MembersScreen extends StatelessWidget {
  const MembersScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Members')),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: () {/* Register member */},
        icon: const Icon(Icons.person_add),
        label: const Text('Register Member'),
      ),
      body: const Center(child: Text('Members list — TODO')),
    );
  }
}
