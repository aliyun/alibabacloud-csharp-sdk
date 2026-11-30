// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class InitAuthVerifyRequest : TeaModel {
        /// <summary>
        /// <para>The security token that you generate for anti-replay and anti-tampering verification.
        /// If this parameter is specified, the CallbackToken field is included in the callback request sent to CallbackUrl.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NMjvQanQgplBSaEI0sL86WnQplB</para>
        /// </summary>
        [NameInMap("CallbackToken")]
        [Validation(Required=false)]
        public string CallbackToken { get; set; }

        /// <summary>
        /// <para>The callback URL for OCR results. The default callback request method is GET. The callback URL must start with https. After OCR recognition is completed, a callback request is sent to this URL, and the certifyId and subcode fields are automatically appended.
        /// Warning</para>
        /// <list type="bullet">
        /// <item><description>The accessibility of this URL is verified before the API is invoked. If the specified URL does not support public network access, a 400 error is returned.</description></item>
        /// <item><description>The callback is executed immediately after the OCR recognition is invoked, but may be delayed due to network or other issues. Accept the request completion notification on the client side first, and then invoke the query API to obtain the result details.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyun.com?callbackToken=100000****&certifyId=shaxxxx&subCode=200">https://www.aliyun.com?callbackToken=100000****&amp;certifyId=shaxxxx&amp;subCode=200</a></para>
        /// </summary>
        [NameInMap("CallbackUrl")]
        [Validation(Required=false)]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// <para>The number of pages of the identity document to be collected by the SDK. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: the front side.</description></item>
        /// <item><description>2: both the front and back sides.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CardPageNumber")]
        [Validation(Required=false)]
        public string CardPageNumber { get; set; }

        /// <summary>
        /// <para>The type of the identity document. Valid values: IDENTITY_CARD.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IDENTITY_CARD</para>
        /// </summary>
        [NameInMap("CardType")]
        [Validation(Required=false)]
        public string CardType { get; set; }

        /// <summary>
        /// <para>The OCR identity document scanning pattern. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>shoot: takes a photo. This is the default value.</description></item>
        /// <item><description>scan: scans the document.</description></item>
        /// <item><description>auto: automatic switchover between photo and scan patterns.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>shoot</para>
        /// </summary>
        [NameInMap("DocScanMode")]
        [Validation(Required=false)]
        public string DocScanMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the anti-counterfeiting detection feature for the identity document. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Y: Enabled.</description></item>
        /// <item><description>N: Disabled. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("IdSpoof")]
        [Validation(Required=false)]
        public string IdSpoof { get; set; }

        /// <summary>
        /// <para>The MetaInfo environment parameter, which must be obtained through the client SDK.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;zimVer&quot;: &quot;3.0.0&quot;,
        ///   &quot;appVersion&quot;: &quot;1&quot;,
        ///   &quot;bioMetaInfo&quot;: &quot;4.1.0:1150****,0&quot;,
        ///   &quot;appName&quot;: &quot;com.aliyun.antcloudauth&quot;,
        ///   &quot;deviceType&quot;: &quot;ios&quot;,
        ///   &quot;osVersion&quot;: &quot;iOS 10.3.2&quot;,
        ///   &quot;apdidToken&quot;: &quot;&quot;,
        ///   &quot;deviceModel&quot;: &quot;iPhone9,1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("MetaInfo")]
        [Validation(Required=false)]
        public string MetaInfo { get; set; }

        /// <summary>
        /// <para>The custom unique business identifier used for subsequent troubleshooting.</para>
        /// <para>The value can contain uppercase and lowercase letters and digits, and can be up to 32 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e0c34a77f5ac40a5aa5e6ed20c******</para>
        /// </summary>
        [NameInMap("OuterOrderNo")]
        [Validation(Required=false)]
        public string OuterOrderNo { get; set; }

        /// <summary>
        /// <para>The product solution to be integrated. Valid values: ID_OCR.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ID_OCR</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The ID of the authentication scene.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000002996</para>
        /// </summary>
        [NameInMap("SceneId")]
        [Validation(Required=false)]
        public long? SceneId { get; set; }

    }

}
