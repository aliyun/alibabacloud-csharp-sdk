// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class GenerateTokenByAuthorizationServerRequest : TeaModel {
        /// <summary>
        /// <para>The application federated credential name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testxxxxx</para>
        /// </summary>
        [NameInMap("application_federated_credential_name")]
        [Validation(Required=false)]
        public string ApplicationFederatedCredentialName { get; set; }

        /// <summary>
        /// <para>The client assertion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJraWQiOiJLRVlLZ0Iyxxxxx</para>
        /// </summary>
        [NameInMap("client_assertion")]
        [Validation(Required=false)]
        public string ClientAssertion { get; set; }

        /// <summary>
        /// <para>The client assertion type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>urn:ietf:params:oauth:client-assertion-type:jwt-bearer</para>
        /// </summary>
        [NameInMap("client_assertion_type")]
        [Validation(Required=false)]
        public string ClientAssertionType { get; set; }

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
        /// <para>The client secret.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CSEHDcHcrUKHw1CuxkJEHPveWRxxxxx</para>
        /// </summary>
        [NameInMap("client_secret")]
        [Validation(Required=false)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// <para>The client certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testxxxxx</para>
        /// </summary>
        [NameInMap("client_x509")]
        [Validation(Required=false)]
        public string ClientX509 { get; set; }

        /// <summary>
        /// <para>The list of intermediate certificates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testxxxxx</para>
        /// </summary>
        [NameInMap("client_x509_chain")]
        [Validation(Required=false)]
        public string ClientX509Chain { get; set; }

        /// <summary>
        /// <para>The authorization code. Required when grant_type is set to authorization_code for the authorization code grant type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CO541xY59EsKniV2wvWDXZ4jiKxxxxx</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The code verifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk</para>
        /// </summary>
        [NameInMap("code_verifier")]
        [Validation(Required=false)]
        public string CodeVerifier { get; set; }

        /// <summary>
        /// <para>The device code. Required when grant_type is set to urn:ietf:params:oauth:grant-type:device_code for the device authorization grant type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DCxxxxxx</para>
        /// </summary>
        [NameInMap("device_code")]
        [Validation(Required=false)]
        public string DeviceCode { get; set; }

        /// <summary>
        /// <para>The grant type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>authorization_code</para>
        /// </summary>
        [NameInMap("grant_type")]
        [Validation(Required=false)]
        public string GrantType { get; set; }

        /// <summary>
        /// <para>The user password.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testxxxxx</para>
        /// </summary>
        [NameInMap("password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The redirect URI. Required when grant_type is set to authorization_code for the authorization code grant type. The value must be identical to the redirect URI used in the authorization code request.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/xxxxx">https://example.com/xxxxx</a></para>
        /// </summary>
        [NameInMap("redirect_uri")]
        [Validation(Required=false)]
        public string RedirectUri { get; set; }

        /// <summary>
        /// <para>The refresh token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RTxxxxx</para>
        /// </summary>
        [NameInMap("refresh_token")]
        [Validation(Required=false)]
        public string RefreshToken { get; set; }

        /// <summary>
        /// <para>The scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>openid</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>userxxxxx</para>
        /// </summary>
        [NameInMap("username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
