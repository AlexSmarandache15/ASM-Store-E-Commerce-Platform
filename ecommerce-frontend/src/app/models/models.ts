export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stock: number;
  category: string;
  imageUrl: string;
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface AuthResponse {
  token: string;
  name: string;
  email: string;
  userId: number;
}

export interface CheckoutRequest {
  userId: number;
  shippingAddress: string;
  city: string;
  country: string;
  zipCode: string;
  items: { productId: number; quantity: number }[];
}

export interface OrderResponse {
  orderId: number;
  totalPrice: number;
  status: string;
  createdAt: string;
}
