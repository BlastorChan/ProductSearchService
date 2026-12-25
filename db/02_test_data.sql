INSERT INTO public.products_catalog (id, name, description, type, weight, brand, country, price)
VALUES
    (1, 'Galaxy S25', 'Flagship Android smartphone', 0, 168, 'Samsung', 'South Korea', 79990.00),
    (2, 'iPad Air 11', 'Thin tablet for work and media', 1, 462, 'Apple', 'China', 64990.00),
    (3, 'ThinkPad X1 Carbon', 'Ultralight business laptop', 2, 1120, 'Lenovo', 'China', 149990.00),
    (4, 'WH-1000XM5', 'Wireless noise-cancelling headphones', 3, 250, 'Sony', 'Malaysia', 29990.00),
    (5, 'Keychron K2 Pro', 'Wireless mechanical keyboard', 4, 780, 'Keychron', 'China', 9990.00),
    (6, 'MX Master 3S', 'Ergonomic wireless mouse', 5, 141, 'Logitech', 'China', 8490.00)
ON CONFLICT (id) DO NOTHING;