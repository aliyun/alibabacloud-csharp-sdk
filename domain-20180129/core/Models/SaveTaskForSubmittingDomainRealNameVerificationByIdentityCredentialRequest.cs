// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class SaveTaskForSubmittingDomainRealNameVerificationByIdentityCredentialRequest : TeaModel {
        /// <summary>
        /// <para>The list of domain names.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun.com,alibabacloud.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public List<string> DomainName { get; set; }

        /// <summary>
        /// <para>The Base64-encoded image of the real-name verification material. The image must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The image is in <b>JPG</b> or <b>BMP</b> format.</description></item>
        /// <item><description>The size of the original image is <b>55 KB to 1 MB</b>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>base64Img</para>
        /// </summary>
        [NameInMap("IdentityCredential")]
        [Validation(Required=false)]
        public string IdentityCredential { get; set; }

        /// <summary>
        /// <para>The certificate number of the real-name verification material, such as the ID card number or Unified Social Credit Code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>000000000000000000</para>
        /// </summary>
        [NameInMap("IdentityCredentialNo")]
        [Validation(Required=false)]
        public string IdentityCredentialNo { get; set; }

        /// <summary>
        /// <para>The type of the certificate used for real-name verification. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SFZ</b>: ID card.</description></item>
        /// <item><description><b>HZ</b>: Passport.</description></item>
        /// <item><description><b>YYZZ</b>: Business license.</description></item>
        /// <item><description><b>ORG</b>: Organization code certificate.</description></item>
        /// <item><description><b>XYDM</b>: Unified Social Credit Code certificate.</description></item>
        /// <item><description><b>TXZ</b>: Mainland Travel Permit for Hong Kong and Macao Residents.</description></item>
        /// </list>
        /// <para>If the certificate you use is not listed above, refer to the <a href="https://help.aliyun.com/document_detail/72209.html">Certificate types supported for real-name verification</a> section to view the value of the corresponding certificate type.</para>
        /// <remarks>
        /// <para>Make sure that the selected certificate type matches the certificate you provide.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SFZ</para>
        /// </summary>
        [NameInMap("IdentityCredentialType")]
        [Validation(Required=false)]
        public string IdentityCredentialType { get; set; }

        /// <summary>
        /// <para>The language of the error message returned by the operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// <para>Default value: <b>en</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The IP address of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("UserClientIp")]
        [Validation(Required=false)]
        public string UserClientIp { get; set; }

    }

}
