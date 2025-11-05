-- ==============================
-- 1. Create clients table
-- ==============================
CREATE TABLE IF NOT EXISTS public.clients
(
    id uuid NOT NULL DEFAULT uuid_generate_v4(),
    name text COLLATE pg_catalog."default" NOT NULL,
    created_at timestamp with time zone NOT NULL DEFAULT now(),
    CONSTRAINT clients_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS public.clients
    OWNER to postgres;

-- ==============================
-- 2. Create searches table
-- ==============================
-- Table: public.searches

-- DROP TABLE IF EXISTS public.searches;

CREATE TABLE IF NOT EXISTS public.searches
(
    id uuid NOT NULL DEFAULT uuid_generate_v4(),
    client_id uuid NOT NULL,
    keyword text COLLATE pg_catalog."default" NOT NULL,
    item_id text COLLATE pg_catalog."default",
    item_name text COLLATE pg_catalog."default",
    searched_at timestamp with time zone NOT NULL DEFAULT now(),
    CONSTRAINT searches_pkey PRIMARY KEY (id),
    CONSTRAINT searches_client_id_fkey FOREIGN KEY (client_id)
        REFERENCES public.clients (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE SET NULL
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS public.searches
    OWNER to postgres;
	
-- Index: idx_searches_client_item

-- DROP INDEX IF EXISTS public.idx_searches_client_item;

CREATE INDEX IF NOT EXISTS idx_searches_client_item
    ON public.searches USING btree
    (client_id ASC NULLS LAST, item_id COLLATE pg_catalog."default" ASC NULLS LAST)
    WITH (fillfactor=100, deduplicate_items=True)
    TABLESPACE pg_default;
	
-- Index: idx_searches_client_searched_at

-- DROP INDEX IF EXISTS public.idx_searches_client_searched_at;

CREATE INDEX IF NOT EXISTS idx_searches_client_searched_at
    ON public.searches USING btree
    (client_id ASC NULLS LAST, searched_at DESC NULLS FIRST)
    WITH (fillfactor=100, deduplicate_items=True)
    TABLESPACE pg_default;

-- ==============================
-- 3. Stored Procedures
-- ==============================

-- PROCEDURE: public.sp_add_client(text)
CREATE OR REPLACE PROCEDURE public.sp_add_client(
	IN clientname text,
	OUT new_client_id uuid,
	OUT new_created_at timestamp with time zone)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    INSERT INTO clients (name)
    VALUES (clientname)
    RETURNING id, created_at INTO new_client_id, new_created_at;
END;
$BODY$;
ALTER PROCEDURE public.sp_add_client(text)
    OWNER TO postgres;

-- PROCEDURE: public.sp_get_client_by_id(uuid)

-- DROP PROCEDURE IF EXISTS public.sp_get_client_by_id(uuid);

CREATE OR REPLACE PROCEDURE public.sp_get_client_by_id(
	IN clientid uuid,
	OUT out_id uuid,
	OUT out_name text,
	OUT out_created_at timestamp with time zone)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    SELECT id, name, created_at
    INTO out_id, out_name, out_created_at
    FROM clients
    WHERE id = clientid;
END;
$BODY$;
ALTER PROCEDURE public.sp_get_client_by_id(uuid)
    OWNER TO postgres;

-- PROCEDURE: public.sp_get_client_by_name(text)

-- DROP PROCEDURE IF EXISTS public.sp_get_client_by_name(text);

CREATE OR REPLACE PROCEDURE public.sp_get_client_by_name(
	IN clientname text,
	OUT out_id uuid,
	OUT out_created_at timestamp with time zone)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    SELECT id, created_at
    INTO out_id, out_created_at
    FROM clients
    WHERE name ILIKE clientname;
END;
$BODY$;
ALTER PROCEDURE public.sp_get_client_by_name(text)
    OWNER TO postgres;

-- PROCEDURE: public.sp_update_client(uuid, text, timestamp with time zone)

-- DROP PROCEDURE IF EXISTS public.sp_update_client(uuid, text, timestamp with time zone);

CREATE OR REPLACE PROCEDURE public.sp_update_client(
	IN clientid uuid,
	IN clientname text,
	IN createdat timestamp with time zone DEFAULT NULL::timestamp with time zone)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    IF EXISTS (SELECT 1 FROM clients WHERE id = clientid) THEN
        
        UPDATE clients
        SET
            name = clientname,
            created_at = createdat
        WHERE id = clientid;
    ELSE
        RAISE EXCEPTION 'Client with ID % does not exist', p_id;
    END IF;
END;
$BODY$;
ALTER PROCEDURE public.sp_update_client(uuid, text, timestamp with time zone)
    OWNER TO postgres;

-- PROCEDURE: public.sp_delete_client_by_id(uuid)

-- DROP PROCEDURE IF EXISTS public.sp_delete_client_by_id(uuid);

CREATE OR REPLACE PROCEDURE public.sp_delete_client_by_id(
	IN client_id uuid,
	OUT rows_affected integer)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    DELETE FROM clients WHERE id = client_id;
    GET DIAGNOSTICS rows_affected = ROW_COUNT;
END;
$BODY$;
ALTER PROCEDURE public.sp_delete_client_by_id(uuid)
    OWNER TO postgres;

-- PROCEDURE: public.sp_add_search(uuid, text, text, text, timestamp without time zone)

-- DROP PROCEDURE IF EXISTS public.sp_add_search(uuid, text, text, text, timestamp without time zone);

CREATE OR REPLACE PROCEDURE public.sp_add_search(
	OUT new_id uuid,
	IN client_id uuid,
	IN keyword text,
	IN item_id text,
	IN item_name text,
	IN searched_at timestamp without time zone)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    INSERT INTO searches (client_id, keyword, item_id, item_name, searched_at)
    VALUES (
        client_id,
        keyword,
        item_id,
        item_name,
        COALESCE(searched_at, NOW())
    )
    RETURNING id INTO new_id;
END;
$BODY$;
ALTER PROCEDURE public.sp_add_search(uuid, text, text, text, timestamp without time zone)
    OWNER TO postgres;

-- PROCEDURE: public.sp_get_top_searches_by_client(uuid)

-- DROP PROCEDURE IF EXISTS public.sp_get_top_searches_by_client(uuid);

CREATE OR REPLACE PROCEDURE public.sp_get_top_searches_by_client(
	IN p_client_id uuid,
	OUT p_refcursor refcursor)
LANGUAGE 'plpgsql'
AS $BODY$
BEGIN
    OPEN p_refcursor FOR
    SELECT *
    FROM searches
    WHERE client_id = p_client_id
      AND searched_at >= NOW() - INTERVAL '30 days'
    ORDER BY searched_at DESC
    LIMIT 20;
END;
$BODY$;
ALTER PROCEDURE public.sp_get_top_searches_by_client(uuid)
    OWNER TO postgres;