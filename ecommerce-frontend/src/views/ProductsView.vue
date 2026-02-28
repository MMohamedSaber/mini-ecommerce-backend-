<template>
    <div class="min-h-screen bg-gray-100 p-8">
        <div class="max-w-5xl mx-auto bg-white shadow-lg rounded-2xl p-8">

            <!-- Header -->
            <div class="flex justify-between items-center mb-8">
                <h1 class="text-3xl font-bold">Products</h1>

                <RouterLink to="/products/create"
                    class="bg-black text-white px-5 py-2 rounded-lg hover:bg-gray-800 transition">
                    + Create Product
                </RouterLink>
            </div>

            <!-- Table -->
            <div class="overflow-x-auto">
                <table class="w-full border-separate border-spacing-y-2">
                    <thead>
                        <tr class="text-left text-gray-600 text-sm uppercase tracking-wide">
                            <th class="pb-3">Name</th>
                            <th class="pb-3">Price</th>
                            <th class="pb-3">Stock</th>
                        </tr>
                    </thead>

                    <tbody>
                        <tr v-for="product in products" :key="product.id"
                            class="bg-gray-50 hover:bg-gray-100 transition rounded-lg">
                            <td class="p-4 font-medium text-gray-800 rounded-l-lg">
                                {{ product.name }}
                            </td>

                            <td class="p-4 text-gray-700">
                                ${{ product.price }}
                            </td>

                            <td class="p-4 rounded-r-lg">
                                <span :class="[
                                    'px-3 py-1 rounded-full text-sm font-medium',
                                    product.availableQuantity > 0
                                        ? 'bg-green-100 text-green-700'
                                        : 'bg-red-100 text-red-600'
                                ]">
                                    {{ product.availableQuantity }}
                                </span>
                            </td>
                        </tr>

                        <!-- Empty State -->
                        <tr v-if="products.length === 0">
                            <td colspan="3" class="text-center py-10 text-gray-400">
                                No products available.
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

        </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const products = ref([])

onMounted(async () => {
    const res = await axios.get('http://localhost:5210/api/products')
    products.value = res.data
})
</script>