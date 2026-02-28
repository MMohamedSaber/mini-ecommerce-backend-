<template>
    <div class="min-h-screen bg-gray-100 p-8">
        <div class="max-w-5xl mx-auto bg-white shadow-lg rounded-2xl p-8">

            <!-- Loading -->
            <div v-if="!order" class="text-center text-gray-500 py-20">
                Loading order details...
            </div>

            <div v-else>

                <!-- Header -->
                <div class="flex justify-between items-center mb-8">
                    <h1 class="text-3xl font-bold">
                        Order #{{ order.id }}
                    </h1>

                    <span class="bg-gray-100 px-4 py-2 rounded-full text-sm text-gray-600">
                        {{ new Date(order.createdAt).toLocaleDateString() }}
                    </span>
                </div>

                <!-- Customer Info -->
                <div class="grid md:grid-cols-2 gap-6 mb-10">
                    <div class="bg-gray-50 p-6 rounded-xl">
                        <p class="text-sm text-gray-500 mb-1">Customer Name</p>
                        <p class="font-semibold text-lg">{{ order.customerName }}</p>
                    </div>

                    <div class="bg-gray-50 p-6 rounded-xl">
                        <p class="text-sm text-gray-500 mb-1">Customer Email</p>
                        <p class="font-semibold text-lg">{{ order.customerEmail }}</p>
                    </div>
                </div>

                <!-- Items Table -->
                <h2 class="text-xl font-semibold mb-4">Order Items</h2>

                <div class="overflow-x-auto mb-8">
                    <table class="w-full border-separate border-spacing-y-2">
                        <thead>
                            <tr class="text-left text-gray-500 text-sm uppercase tracking-wide">
                                <th class="pb-3">Product</th>
                                <th class="pb-3">Quantity</th>
                                <th class="pb-3">Unit Price</th>
                                <th class="pb-3">Total</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr v-for="item in order.orderItems" :key="item.id"
                                class="bg-gray-50 hover:bg-gray-100 transition rounded-lg">
                                <td class="p-4 font-medium rounded-l-lg">
                                    {{ item.product.name }}
                                </td>

                                <td class="p-4">
                                    {{ item.quantity }}
                                </td>

                                <td class="p-4">
                                    ${{ item.unitPrice }}
                                </td>

                                <td class="p-4 font-semibold rounded-r-lg">
                                    ${{ item.quantity * item.unitPrice }}
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>

                <!-- Totals Section -->
                <div class="flex justify-end">
                    <div class="w-full max-w-sm bg-gray-50 p-6 rounded-xl space-y-3">

                        <div class="flex justify-between text-gray-600">
                            <span>Discount</span>
                            <span>{{ order.discountRate * 100 }}%</span>
                        </div>

                        <div class="flex justify-between text-xl font-bold border-t pt-4">
                            <span>Final Total</span>
                            <span>${{ order.finalTotal }}</span>
                        </div>

                    </div>
                </div>

            </div>

        </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import axios from 'axios'

const route = useRoute()
const order = ref(null)

onMounted(async () => {
    const res = await axios.get(`http://localhost:5210/api/orders/${route.params.id}`)
    order.value = res.data
})
</script>