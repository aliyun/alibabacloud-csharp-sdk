// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class CreateCertificateRequestRequest : TeaModel {
        /// <summary>
        /// <para>The domain name to bind to the certificate. You can specify only one domain name.</para>
        /// <remarks>
        /// <para>The domain name must match the specification of the certificate to apply for, which is specified by the <b>ProductCode</b> parameter. When you apply for a single-domain certificate, you must specify a single domain name. When you apply for a wildcard certificate, you must specify a wildcard domain name, such as <c>*.aliyundoc.com</c>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The email address of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1390000****</para>
        /// </summary>
        [NameInMap("Phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <para>The specification of the certificate to apply for. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>digicert-free-1-free</b> (default): a free 3-month DV certificate for individual testing. Available only on the Alibaba Cloud China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-free-1-free</b>: a 12-month DV certificate for individual testing (Pro). Available only on the Alibaba Cloud China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-dv-1-starter</b>: a DigiCert DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-1-starter</b>: a GeoTrust DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-w-starter</b>: a GeoTrust DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-1-personal</b>: a GlobalSign DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-w-advanced</b>: a GlobalSign DV wildcard certificate.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>symantec-dv-1-starter</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<CreateCertificateRequestRequestTags> Tags { get; set; }
        public class CreateCertificateRequestRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:rm:rgId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The name of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tom</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The verification method for domain name ownership. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>DNS</b>: DNS verification. You can verify the ownership of the domain name by adding a TXT DNS record for the domain name on the DNS management platform. You must have the management permissions on DNS resolution to complete the verification.</para>
        /// </description></item>
        /// <item><description><para><b>FILE</b>: file verification. You can verify the ownership of the domain name by creating a specified file on the domain name server. You must have the administrator permissions on the domain name server to complete the verification.</para>
        /// </description></item>
        /// </list>
        /// <para>For more information about the two verification methods, see <a href="https://help.aliyun.com/document_detail/48016.html">How do I configure domain name authorization verification?</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DNS</para>
        /// </summary>
        [NameInMap("ValidateType")]
        [Validation(Required=false)]
        public string ValidateType { get; set; }

    }

}
