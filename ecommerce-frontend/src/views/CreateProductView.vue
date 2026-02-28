<template>
    <div class="min-h-screen bg-gray-100 flex items-center justify-center p-6">
        <div class="w-full max-w-2xl bg-white shadow-lg rounded-2xl p-8">

            <h1 class="text-3xl font-bold text-center mb-10">Create Product</h1>

            <div class="space-y-5">

                <input v-model="form.name" placeholder="Product Name"
                    class="w-full border border-gray-300 p-3 rounded-lg focus:outline-none focus:ring-2 focus:ring-black transition" />

                <input v-model.number="form.price" type="number" placeholder="Price"
                    class="w-full border border-gray-300 p-3 rounded-lg focus:outline-none focus:ring-2 focus:ring-black transition" />

                <input v-model.number="form.availableQuantity" type="number" placeholder="Stock Quantity"
                    class="w-full border border-gray-300 p-3 rounded-lg focus:outline-none focus:ring-2 focus:ring-black transition" />

                <div v-if="error" class="bg-red-100 border border-red-300 text-red-700 px-4 py-3 rounded-lg text-sm">
                    {{ error }}
                </div>

                <div v-if="success"
                    class="bg-green-100 border border-green-300 text-green-700 px-4 py-3 rounded-lg text-sm">
                    Product created successfully!
                </div>

                <button @click="submitProduct"
                    class="w-full bg-black text-white py-3 rounded-xl hover:bg-gray-800 transition font-semibold text-lg shadow-md">
                    Create Product
                </button>

            </div>
        </div>
    </div>
</template>

<script setup>
import { ref } from 'vue'
import axios from 'axios'

const form = ref({ name: '', price: null, availableQuantity: null })
const error = ref('')
const success = ref(false)

const submitProduct = async () => {
    try {
        error.value = ''
        success.value = false
        await axios.post('http://localhost:5210/api/products', form.value)
        success.value = true
        form.value = { name: '', price: null, availableQuantity: null }
    } catch (err) {
        error.value = err.response?.data || 'Something went wrong'
    }
}
</script>