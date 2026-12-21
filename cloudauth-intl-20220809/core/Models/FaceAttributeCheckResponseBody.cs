// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class FaceAttributeCheckResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message.</para>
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
        /// <para>86C40EC3-5940-5F47-995C-BFE90B70E540</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The return result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;Passed&quot;: &quot;Y&quot;,
        ///     &quot;FaceAttributeInfo&quot;: &quot;{&quot;glasses&quot;:0,&quot;tattoo&quot;:0,&quot;expression&quot;:0,&quot;gender&quot;:1,&quot;smoking&quot;:0,&quot;hat&quot;:0,&quot;env&quot;:&quot;other&quot;,&quot;age&quot;:37,&quot;others&quot;:0,&quot;mask&quot;:0}&quot;,
        ///     &quot;SubCode&quot;: &quot;200&quot;,
        ///     &quot;TransactionId&quot;: &quot;hk573be80f944d95ac812e0*******&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public FaceAttributeCheckResponseBodyResult Result { get; set; }
        public class FaceAttributeCheckResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>Detects the facial attributes of the primary face in the uploaded image. The primary face is the one closest to the camera, with the largest facial area, and clearly visible. The detection result is returned as a string for decision-making.</para>
            /// <para>The returned fields are defined as follows:</para>
            /// <para><b>gender</b>: The gender of the primary person. A value of 1 indicates male, and 0 indicates female.</para>
            /// <para><b>glasses</b>: Indicates whether the primary person is wearing glasses. A value of 1 indicates that glasses are detected, and 0 indicates that no glasses are detected.</para>
            /// <para><b>hat</b>: Indicates whether the primary person is wearing a hat, including a headscarf or veil. A value of 1 indicates that a hat is detected, and 0 indicates that no hat is detected.</para>
            /// <para><b>mask</b>: Indicates whether the primary person is wearing a mask. A value of 1 indicates that a mask is detected, and 0 indicates that no mask is detected.</para>
            /// <para><b>tattoo</b>: Indicates whether the primary person has a visible tattoo. A value of 1 indicates that a tattoo is detected, and 0 indicates that no tattoo is detected.</para>
            /// <para><b>smoking</b>: Indicates whether the primary person is smoking. A value of 1 indicates that smoking is detected, and 0 indicates that no smoking is detected.</para>
            /// <para><b>others</b>: Indicates whether other people appear in the image besides the primary person. A value of 1 indicates that other people are detected, and 0 indicates that no other people are detected.</para>
            /// <para><b>env</b>: The environment where the primary person is located, such as an office, factory, hospital, or inside a vehicle. Valid values: office, hospital, factory, vehical, and other.</para>
            /// <para><b>expression</b>: Indicates whether the primary person has an exaggerated expression, which refers to a strong facial expression that significantly differs from a natural or calm state. A value of 1 indicates that an exaggerated expression is detected, and 0 indicates that no exaggerated expression is detected.</para>
            /// <para><b>age</b>: The actual age in years of the primary person.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///         gender: 1
            ///         glasses: 0
            ///         hat: 1
            ///         mask: 1
            ///         tattoo: 0
            ///         smoking: 0
            ///         others: 1
            ///         env：office
            ///         expression：1
            ///         age：16
            /// }</para>
            /// </summary>
            [NameInMap("FaceAttributeInfo")]
            [Validation(Required=false)]
            public string FaceAttributeInfo { get; set; }

            /// <summary>
            /// <para>Indicates whether the authentication is passed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Y: Passed.</description></item>
            /// <item><description>N: Not passed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Y</para>
            /// </summary>
            [NameInMap("Passed")]
            [Validation(Required=false)]
            public string Passed { get; set; }

            /// <summary>
            /// <para>The description of the authentication result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("SubCode")]
            [Validation(Required=false)]
            public string SubCode { get; set; }

            /// <summary>
            /// <para>The unique identifier of the authentication request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hk573be80f944d95ac812e0*******a8</para>
            /// </summary>
            [NameInMap("TransactionId")]
            [Validation(Required=false)]
            public string TransactionId { get; set; }

        }

    }

}
