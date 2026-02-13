namespace CsBackend.Api.DTOs.Auth;

public record class RegisterUserDto(

    /*
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    email varchar(255) NOT NULL,
    username varchar(100),
    password_hash varchar(255) NOT NULL,
    full_name varchar(255),
    profile_picture_url varchar(512),
    subscription_tier varchar(20) DEFAULT 'FREE'::character varying,
    is_admin boolean DEFAULT false,
    is_active boolean DEFAULT true,
    email_verified boolean DEFAULT false,
    created_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    updated_at timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
    last_login timestamp without time zone,
    PRIMARY KEY(id)
    */
    string Username,
    string Email,
    string Password,
    string Name,
    string Surname,
    string Role = "FREE"

);