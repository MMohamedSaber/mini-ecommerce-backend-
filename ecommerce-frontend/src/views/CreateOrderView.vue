<template>
    <div class="min-h-screen bg-gray-100 flex items-center justify-center p-6">
        <div class="w-full max-w-3xl bg-white shadow-xl rounded-2xl p-8">

            <!-- Title -->
            <h1 class="text-3xl font-bold text-center mb-8">Create Order</h1>

            <!-- Customer Info -->
            <div class="mb-8">
                <div class="flex items-center gap-3 mb-4">
                    <h2 class="text-xl font-semibold">Customer Info</h2>
                    <div class="flex-1 h-px bg-gray-300"></div>
                </div>

                <div class="space-y-4">
                    <input v-model="form.customerName" placeholder="Enter customer name"
                        class="border border-gray-300 focus:border-black focus:ring-1 focus:ring-black transition p-3 w-full rounded-lg outline-none" />

                    <input v-model="form.customerEmail" placeholder="Enter customer email"
                        class="border border-gray-300 focus:border-black focus:ring-1 focus:ring-black transition p-3 w-full rounded-lg outline-none" />
                </div>
            </div>

            <!-- Order Items -->
            <div class="mb-8">
                <div class="flex items-center gap-3 mb-4">
                    <h2 class="text-xl font-semibold">Order Items</h2>
                    <div class="flex-1 h-px bg-gray-300"></div>
                </div>

                <div v-for="(item, index) in form.orderItems" :key="index" class="flex flex-col md:flex-row gap-3 mb-4">
                    <select v-model="item.productId"
                        class="border border-gray-300 focus:border-black focus:ring-1 focus:ring-black transition p-3 rounded-lg flex-1 outline-none">
                        <option disabled value="">Select Product</option>
                        <option v-for="product in products" :key="product.id" :value="product.id">
                            {{ product.name }} - ${{ product.price }}
                        </option>
                    </select>

                    <input v-model.number="item.quantity" type="number" min="1"
                        class="border border-gray-300 focus:border-black focus:ring-1 focus:ring-black transition p-3 rounded-lg w-24 outline-none" />

                    <button @click="removeItem(index)"
                        class="bg-red-500 hover:bg-red-600 text-white px-4 rounded-lg transition">
                        Remove
                    </button>
                </div>

                <button @click="addItem"
                    class="flex items-center gap-2 border border-blue-500 text-blue-600 hover:bg-blue-50 px-4 py-2 rounded-lg transition">
                    + Add Item
                </button>
            </div>

            <!-- Error Alert -->
            <div v-if="error" class="bg-red-100 text-red-700 border border-red-300 p-3 rounded-lg mb-6">
                {{ error }}
            </div>

            <!-- Submit -->
            <div class="text-center">
                <button @click="submitOrder"
                    class="bg-gradient-to-r from-gray-800 to-black hover:opacity-90 text-white px-8 py-3 rounded-xl shadow-md transition text-lg font-semibold">
                    Submit Order
                </button>
            </div>

        </div>
    </div>
</template>
<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import axios from 'axios'

const router = useRouter()
const products = ref([])
const error = ref('')

const form = ref({
    customerName: '',
    customerEmail: '',
    orderItems: [{ productId: '', quantity: 1 }]
})

onMounted(async () => {
    const res = await axios.get('http://localhost:5210/api/products')
    products.value = res.data
})

const addItem = () => {
    form.value.orderItems.push({ productId: '', quantity: 1 })
}

const removeItem = (index) => {
    form.value.orderItems.splice(index, 1)
}

const submitOrder = async () => {
    try {
        error.value = ''
        const res = await axios.post('http://localhost:5210/api/orders', form.value)
        router.push(`/orders/${res.data.id}`)
    } catch (err) {
        error.value = err.response?.data || 'Something went wrong'
    }
}
</script>