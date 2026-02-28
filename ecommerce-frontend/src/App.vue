<template>
  <div class="min-h-screen bg-gray-100">
    <nav class="bg-white border-b px-8 py-4 flex gap-6">
      <RouterLink to="/products" class="text-gray-600 hover:text-black font-medium">Products</RouterLink>
      <RouterLink to="/products/create" class="text-gray-600 hover:text-black font-medium">Create Product</RouterLink>
      <RouterLink to="/orders/create" class="text-gray-600 hover:text-black font-medium">Create Order</RouterLink>
    </nav>
    <RouterView />
  </div>
</template>