SUPABASE DATABASE SETUP INSTRUCTIONS
====================================

Supabase Credentials:
- URL: https://tuqedvtzvpjszsogeamj.supabase.co
- API Key (Anon): eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InR1cWVkdnR6dnBqc3pzb2dlYW1qIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODYzMzIyNzYsImV4cCI6MjEwMTkwODI3Nn0.oxYSuxtSIvuT6qzmgwZgaXX2llnkj4vsPdDfV90gHsg
- Database Password: dipakbhandari@121

STEP 1: Run this SQL in Supabase SQL Editor
============================================

CREATE TABLE IF NOT EXISTS public.Users (
  id BIGSERIAL PRIMARY KEY,
  login_user VARCHAR(50) UNIQUE NOT NULL,
  password_user VARCHAR(255) NOT NULL,
  permission BOOLEAN DEFAULT false,
  created_at TIMESTAMP WITH TIME ZONE DEFAULT TIMEZONE('UTC'::text, NOW())
);

CREATE TABLE IF NOT EXISTS public.Inventory (
  id BIGSERIAL PRIMARY KEY,
  type_of VARCHAR(100) NOT NULL,
  count_of INTEGER NOT NULL,
  supplier VARCHAR(100) NOT NULL,
  price INTEGER NOT NULL,
  created_at TIMESTAMP WITH TIME ZONE DEFAULT TIMEZONE('UTC'::text, NOW())
);

CREATE INDEX IF NOT EXISTS idx_users_login ON public.Users(login_user);
CREATE INDEX IF NOT EXISTS idx_inventory_type ON public.Inventory(type_of);

ALTER TABLE public.Users ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.Inventory ENABLE ROW LEVEL SECURITY;

DROP POLICY IF EXISTS "Enable read access for all users" ON public.Users;
DROP POLICY IF EXISTS "Enable insert for all users" ON public.Users;
DROP POLICY IF EXISTS "Enable update for all users" ON public.Users;
DROP POLICY IF EXISTS "Enable delete for all users" ON public.Users;

CREATE POLICY "Enable read access for all users" ON public.Users
  FOR SELECT USING (true);
CREATE POLICY "Enable insert for all users" ON public.Users
  FOR INSERT WITH CHECK (true);
CREATE POLICY "Enable update for all users" ON public.Users
  FOR UPDATE USING (true) WITH CHECK (true);
CREATE POLICY "Enable delete for all users" ON public.Users
  FOR DELETE USING (true);

DROP POLICY IF EXISTS "Enable read access for all users" ON public.Inventory;
DROP POLICY IF EXISTS "Enable insert for all users" ON public.Inventory;
DROP POLICY IF EXISTS "Enable update for all users" ON public.Inventory;
DROP POLICY IF EXISTS "Enable delete for all users" ON public.Inventory;

CREATE POLICY "Enable read access for all users" ON public.Inventory
  FOR SELECT USING (true);
CREATE POLICY "Enable insert for all users" ON public.Inventory
  FOR INSERT WITH CHECK (true);
CREATE POLICY "Enable update for all users" ON public.Inventory
  FOR UPDATE USING (true) WITH CHECK (true);
CREATE POLICY "Enable delete for all users" ON public.Inventory
  FOR DELETE USING (true);

GRANT USAGE ON SCHEMA public TO anon;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.Users TO anon;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.Inventory TO anon;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO anon;

STEP 2: Insert Default Admin User
==================================

DELETE FROM public.Users WHERE login_user = 'admin';
INSERT INTO public.Users (login_user, password_user, permission, created_at)
VALUES ('admin', '0192023A7BFD334F03F55F72AA00BA7E', true, NOW());

Admin User Credentials:
- Username: admin
- Password: admin123

STEP 3: Insert Sample Data (Optional)
======================================

DELETE FROM public.Inventory;
INSERT INTO public.Inventory (type_of, count_of, supplier, price, created_at)
VALUES 
  ('Laptop', 5, 'TechSupply Co', 50000, NOW()),
  ('Mouse', 25, 'PeripheralStore', 500, NOW()),
  ('Keyboard', 15, 'ElectroMart', 1500, NOW()),
  ('Monitor', 8, 'DisplayPro', 15000, NOW()),
  ('USB Cable', 100, 'CableMart', 100, NOW());

STEP 4: Verify Setup
====================

SELECT * FROM public.Users;
SELECT * FROM public.Inventory;

Both queries should return data if setup is successful.
