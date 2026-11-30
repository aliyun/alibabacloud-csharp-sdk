// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class DescribeFaceVerifyResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success, and other values indicate failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>130A2C10-B9EE-4D84-88E3-5384FF039795</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result information.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public DescribeFaceVerifyResponseBodyResultObject ResultObject { get; set; }
        public class DescribeFaceVerifyResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The result of degraded authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;certifyId&quot;:&quot;ab110b7bbfea6631b37bc472797ac923&quot;,&quot;degradeType&quot;:&quot;ALIPAY&quot;,&quot;passed&quot;:&quot;T&quot;}</para>
            /// </summary>
            [NameInMap("DegradeInfo")]
            [Validation(Required=false)]
            public string DegradeInfo { get; set; }

            /// <summary>
            /// <para>The device risk tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ROOT,VPN,HOOK</para>
            /// </summary>
            [NameInMap("DeviceRisk")]
            [Validation(Required=false)]
            public string DeviceRisk { get; set; }

            /// <summary>
            /// <para>The device token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>McozS1ZWRcRZStlERcZZo_QOytx5jcgZoZJEoRLOxxxxxxx</para>
            /// </summary>
            [NameInMap("DeviceToken")]
            [Validation(Required=false)]
            public string DeviceToken { get; set; }

            /// <summary>
            /// <para>The subject information of the authentication. This parameter is empty in common authentication scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("IdentityInfo")]
            [Validation(Required=false)]
            public string IdentityInfo { get; set; }

            /// <summary>
            /// <para>The attachment information of the authenticated subject, which mainly includes image materials. The value is in JSON format. For more information, see the following example.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;faceAttack&quot;: &quot;F&quot;,&quot;facialPictureFront&quot;: {&quot;qualityScore&quot;: 88.3615493774414,&quot;pictureUrl&quot;: &quot;<a href="https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg%22,%22ossBucketName">https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg&quot;,&quot;ossBucketName</a>&quot;: &quot;cn-shanghai-aliyun-cloudauth-1260051251634779&quot;,&quot;ossObjectName&quot;: &quot;verify/1260051251634779/6ba7bcfccf33f56cdb44ed086f36ce3e0.jpeg&quot;}}</para>
            /// </summary>
            [NameInMap("MaterialInfo")]
            [Validation(Required=false)]
            public string MaterialInfo { get; set; }

            /// <summary>
            /// <para>Specifies whether the authentication is passed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>T: Passed.</description></item>
            /// <item><description>F: Not passed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>T</para>
            /// </summary>
            [NameInMap("Passed")]
            [Validation(Required=false)]
            public string Passed { get; set; }

            /// <summary>
            /// <para>The description of the authentication result. For more information, see the SubCode description below.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("SubCode")]
            [Validation(Required=false)]
            public string SubCode { get; set; }

            /// <summary>
            /// <para>Indicates whether the response is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public string Success { get; set; }

            /// <summary>
            /// <para>The identity information entered by the user and the corresponding encoding recorded in the rare character mode. The returned data is a JSON-formatted string. If the name does not contain rare characters, an empty string is returned.</para>
            /// <list type="bullet">
            /// <item><description><para>name: The name entered by the user.</para>
            /// </description></item>
            /// <item><description><para>verifyName: The final name encoding that passes the verification. For example, if a rare character is verified through transcoding, the user enters &quot;Wang Xiansheng&quot; but the actual verified name is &quot;Wang Xiansheng&quot;.</para>
            /// </description></item>
            /// <item><description><para>number: The ID card number entered by the user.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///   &quot;number&quot;: &quot;610***********1110&quot;,
            ///   &quot;name&quot;: &quot;Mr. Wang&quot;,
            ///   &quot;verifyName&quot;: &quot;Mr. W&quot;
            /// }</para>
            /// </summary>
            [NameInMap("UserInfo")]
            [Validation(Required=false)]
            public string UserInfo { get; set; }

        }

    }

}
