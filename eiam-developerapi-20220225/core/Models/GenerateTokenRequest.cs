// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class GenerateTokenRequest : TeaModel {
        /// <summary>
        /// <para>The client ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>app_mkv7rgt4d7i4u7zqtzev2mxxxx</para>
        /// </summary>
        [NameInMap("client_id")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The client secret. This value is required when grant_type is client_credentials and the client_secret_post method is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CSEHDcHcrUKHw1CuxkJEHPveWRXBGqVqRsxxxx</para>
        /// </summary>
        [NameInMap("client_secret")]
        [Validation(Required=false)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// <para>The authorization code. This parameter is required when grant_type is authorization_code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CO541xY59EsKniV2wvWDXZ4jiKxxxxx</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The code verifier used when the PKCE mechanism is enabled in the authorization code grant mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk</para>
        /// </summary>
        [NameInMap("code_verifier")]
        [Validation(Required=false)]
        public string CodeVerifier { get; set; }

        /// <summary>
        /// <para>The device code. This parameter is required when grant_type is urn:ietf:params:oauth:grant-type:device_code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DCxxxxxx</para>
        /// </summary>
        [NameInMap("device_code")]
        [Validation(Required=false)]
        public string DeviceCode { get; set; }

        /// <summary>
        /// <para>The excluded tag.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ATxxx</para>
        /// </summary>
        [NameInMap("exclusive_tag")]
        [Validation(Required=false)]
        public string ExclusiveTag { get; set; }

        /// <summary>
        /// <para>The grant type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>client_credentials: Client credentials grant. Requires client_id and client_secret.</description></item>
        /// <item><description>refresh_token: Refresh token.</description></item>
        /// <item><description>authorization_code: Authorization code grant.</description></item>
        /// <item><description>urn:ietf:params:oauth:grant-type:device_code: Device flow.</description></item>
        /// <item><description>password: Password grant.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client_credentials</para>
        /// </summary>
        [NameInMap("grant_type")]
        [Validation(Required=false)]
        public string GrantType { get; set; }

        /// <summary>
        /// <para>The username. This parameter is required in the password grant mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ExamplePassword123!</para>
        /// </summary>
        [NameInMap("password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The redirect URI. This parameter is required when grant_type is authorization_code. It must be the same as the redirect URI used in the authorization code request.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/xxxxx">https://example.com/xxxxx</a></para>
        /// </summary>
        [NameInMap("redirect_uri")]
        [Validation(Required=false)]
        public string RedirectUri { get; set; }

        /// <summary>
        /// <para>The refresh token. This parameter is required when grant_type is refresh_token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ATxxx</para>
        /// </summary>
        [NameInMap("refresh_token")]
        [Validation(Required=false)]
        public string RefreshToken { get; set; }

        /// <summary>
        /// <para>The scope. This parameter is optional. Multiple values are supported and must be separated by spaces. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>openid </description></item>
        /// <item><description>email</description></item>
        /// <item><description>phone</description></item>
        /// <item><description>profile</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>openid</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The username. This parameter is required in the password grant mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uesrname_001</para>
        /// </summary>
        [NameInMap("username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
