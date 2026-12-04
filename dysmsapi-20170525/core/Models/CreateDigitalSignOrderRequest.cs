// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateDigitalSignOrderRequest : TeaModel {
        /// <summary>
        /// <para>Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("ExtendMessage")]
        [Validation(Required=false)]
        public string ExtendMessage { get; set; }

        /// <summary>
        /// <para>The qualification information. This parameter is required when you create a signature. It is also required when you update a signature and change the qualification information.</para>
        /// <list type="bullet">
        /// <item><description>qualificationCompanyName: the enterprise name. Only the middle dot (·), Chinese brackets (【】 and （）), English parentheses (()), and spaces are supported. Other symbols or number-only names are not allowed. The length cannot exceed 150 characters.</description></item>
        /// <item><description>qualificationOrganizationCode: the unified social credit code of the enterprise. Only an 18-character unified social credit code consisting of digits and uppercase or lowercase English letters is supported.</description></item>
        /// <item><description>qualificationAdminName: the name of the handler (in Chinese) or the legal representative.</description></item>
        /// <item><description>qualificationAdminIDCard: the ID card number of the handler. Only 18-character ID card numbers consisting of digits and letters are supported.</description></item>
        /// <item><description>qualificationLegalPersonName: the name of the legal representative or the handler.</description></item>
        /// <item><description>qualificationLegalPersonIDCard: the ID card number of the legal representative. Only 18-character ID card numbers consisting of digits and letters are supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;qualificationCompanyName&quot;: &quot;Ali Aba&quot;,
        ///   &quot;qualificationOrganizationCode&quot;: &quot;91330106MA2A0XABCD&quot;,
        ///   &quot;qualificationLegalPersonName&quot;: &quot;Zhang San&quot;,
        ///   &quot;qualificationLegalPersonIDCard&quot;: &quot;110105199001011234&quot;,
        ///   &quot;qualificationAdminName&quot;: &quot;Li Si&quot;,
        ///   &quot;qualificationAdminIDCard&quot;: &quot;11010519900101****&quot;
        /// }</para>
        /// </summary>
        [NameInMap("OrderContext")]
        [Validation(Required=false)]
        public Dictionary<string, object> OrderContext { get; set; }

        /// <summary>
        /// <para>Required. The request type. Specifies the signature management operation to perform based on the enumerated values: create, update, or delete.</para>
        /// <list type="bullet">
        /// <item><description>UPDATE_DIGITALSMS_SIGN (Update)</description></item>
        /// <item><description>DELETE_DIGITALSMS_SIGN (Delete)</description></item>
        /// <item><description>CREATE_DIGITALSMS_SIGN (Create)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE_DIGITALSMS_SIGN</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>41</para>
        /// </summary>
        [NameInMap("QualificationId")]
        [Validation(Required=false)]
        public long? QualificationId { get; set; }

        /// <summary>
        /// <para>Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>49</para>
        /// </summary>
        [NameInMap("QualificationVersion")]
        [Validation(Required=false)]
        public long? QualificationVersion { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The signature ID. The unique identifier of the signature in the system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("SignId")]
        [Validation(Required=false)]
        public long? SignId { get; set; }

        /// <summary>
        /// <para>The industry type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: General.</description></item>
        /// <item><description>1: E-commerce retail.
        /// This parameter is required when you create or update a signature. It is optional when you delete a signature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SignIndustry")]
        [Validation(Required=false)]
        public long? SignIndustry { get; set; }

        /// <summary>
        /// <para>The signature name. This parameter is required when you create, update, or delete a signature.</para>
        /// <ol>
        /// <item><description>The signature name can contain only Chinese characters, a combination of Chinese and English characters, a combination of Chinese characters and numbers, or a combination of English characters and numbers. The length must be 2 to 16 characters.</description></item>
        /// <item><description>Input limits:</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description>Special characters are not allowed, including but not limited to $, &amp;, %, #, @, !, ^, *, (, ), _, +, -, =, {, }, [, ], |, ;, :, &quot;, &quot;, &lt;, &gt;, ,, ., /, ?, ~, and `.</description></item>
        /// <item><description>Names containing only English letters are not supported.</description></item>
        /// <item><description>Names containing only numbers are not supported. Spaces are strictly prohibited, including single or multiple consecutive spaces.</description></item>
        /// <item><description>Emojis are not allowed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>阿里云商城</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The signature source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Enterprise or institution.</description></item>
        /// <item><description>2: App.</description></item>
        /// <item><description>4: E-commerce or flagship store.</description></item>
        /// <item><description>5: Trademark name.
        /// This parameter is required when you create or update a signature. It is optional when you delete a signature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SignSource")]
        [Validation(Required=false)]
        public long? SignSource { get; set; }

        /// <summary>
        /// <para>Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>110000001750080</para>
        /// </summary>
        [NameInMap("Submitter")]
        [Validation(Required=false)]
        public string Submitter { get; set; }

    }

}
