import 'package:flutter/material.dart';

class CollectionsScreen extends StatelessWidget {
  const CollectionsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Collections')),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: () {/* Open new collection sheet */},
        icon: const Icon(Icons.add),
        label: const Text('New Sheet'),
      ),
      body: const Center(child: Text('Collection sheets — TODO')),
    );
  }
}
