// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class VerifyMaterialResponseBody : TeaModel {
        /// <summary>
        /// <para>The comparison score between the submitted face photo and the authoritative data during the authentication process. Valid values: <b>0</b> to <b>100</b>.</para>
        /// <para>Refer to the following confidence thresholds:</para>
        /// <list type="bullet">
        /// <item><description>When the false acceptance rate (FAR) is 0.001%, the corresponding threshold is 95.</description></item>
        /// <item><description>When the FAR is 0.01%, the corresponding threshold is 90.</description></item>
        /// <item><description>When the FAR is 0.1%, the corresponding threshold is 80.</description></item>
        /// <item><description>When the FAR is 1%, the corresponding threshold is 60.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This field only indicates the comparison result between the face and the authoritative data and serves as a reference score. Do not use this score alone as the pass or fail criterion. For the comprehensive authentication result, refer to the <b>VerifyStatus</b> field. The <b>VerifyStatus</b> result combines the face and authoritative data comparison with various other strategies to improve the security level.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>97</para>
        /// </summary>
        [NameInMap("AuthorityComparisionScore")]
        [Validation(Required=false)]
        public float? AuthorityComparisionScore { get; set; }

        /// <summary>
        /// <para>The comparison score between the submitted face photo and the face on the front side of the ID card during the authentication process. Valid values: <b>0</b> to <b>100</b>.</para>
        /// <para>Refer to the following confidence thresholds:</para>
        /// <list type="bullet">
        /// <item><description>When the false acceptance rate (FAR) is 0.001%, the corresponding threshold is 95.</description></item>
        /// <item><description>When the FAR is 0.01%, the corresponding threshold is 90.</description></item>
        /// <item><description>When the FAR is 0.1%, the corresponding threshold is 80.</description></item>
        /// <item><description>When the FAR is 1%, the corresponding threshold is 60.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>97</para>
        /// </summary>
        [NameInMap("IdCardFaceComparisonScore")]
        [Validation(Required=false)]
        public float? IdCardFaceComparisonScore { get; set; }

        /// <summary>
        /// <para>The authentication materials.</para>
        /// </summary>
        [NameInMap("Material")]
        [Validation(Required=false)]
        public VerifyMaterialResponseBodyMaterial Material { get; set; }
        public class VerifyMaterialResponseBodyMaterial : TeaModel {
            /// <summary>
            /// <para>The global image captured by the camera and collected by the ID Verification SDK.</para>
            /// <remarks>
            /// <para>This parameter takes effect only after it is configured. If you need to use this parameter, submit a <a href="https://selfservice.console.aliyun.com/ticket/category/cloudauth/today">ticket</a> to contact us.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://image-demo.img-cn-hangzhou.aliyuncs.com/face-global-example.jpg">http://image-demo.img-cn-hangzhou.aliyuncs.com/face-global-example.jpg</a></para>
            /// </summary>
            [NameInMap("FaceGlobalUrl")]
            [Validation(Required=false)]
            public string FaceGlobalUrl { get; set; }

            /// <summary>
            /// <para>The HTTP or HTTPS URL of the front-facing portrait photo, which corresponds to the <b>FaceImageUrl</b> request parameter. The URL is valid for 5 minutes. Store the image in your own storage to prevent usage issues.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://image-demo.img-cn-hangzhou.aliyuncs.com/example.jpg">http://image-demo.img-cn-hangzhou.aliyuncs.com/example.jpg</a></para>
            /// </summary>
            [NameInMap("FaceImageUrl")]
            [Validation(Required=false)]
            public string FaceImageUrl { get; set; }

            /// <summary>
            /// <para>Specifies whether the face is wearing a mask. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: A mask is worn.</description></item>
            /// <item><description><b>false</b>: No mask is worn.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("FaceMask")]
            [Validation(Required=false)]
            public string FaceMask { get; set; }

            /// <summary>
            /// <para>The quality of the front-facing portrait photo. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>UNQUALIFIED</b>: Poor photo quality.</description></item>
            /// <item><description><b>LOW</b>: Low.</description></item>
            /// <item><description><b>NORMAL</b>: Normal.</description></item>
            /// <item><description><b>HIGH</b>: High.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("FaceQuality")]
            [Validation(Required=false)]
            public string FaceQuality { get; set; }

            /// <summary>
            /// <para>The OCR result of the ID card information.</para>
            /// <remarks>
            /// <para>If the front and back sides of the ID card are not provided during the authentication process, the OCR result of the ID card information is not returned. Even if the front and back sides of the ID card are provided, the system does not guarantee that all information on the ID card is returned. If OCR fails to recognize certain information due to photo quality issues, the OCR information may be incomplete. Do not strongly rely on the ID card OCR information in your business.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("IdCardInfo")]
            [Validation(Required=false)]
            public VerifyMaterialResponseBodyMaterialIdCardInfo IdCardInfo { get; set; }
            public class VerifyMaterialResponseBodyMaterialIdCardInfo : TeaModel {
                /// <summary>
                /// <para>The address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>No. 969 Wenyi West Road, Yuhang District, Hangzhou City, Zhejiang Province</para>
                /// </summary>
                [NameInMap("Address")]
                [Validation(Required=false)]
                public string Address { get; set; }

                /// <summary>
                /// <para>The issuing authority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hangzhou Municipal Public Security Bureau</para>
                /// </summary>
                [NameInMap("Authority")]
                [Validation(Required=false)]
                public string Authority { get; set; }

                /// <summary>
                /// <para>The HTTP or HTTPS URL of the image for the back side of the ID card. The URL is valid for 5 minutes. Store the image in your own storage to prevent usage issues.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://image-demo.img-cn-hangzhou.aliyuncs.com/example3.jpg">http://image-demo.img-cn-hangzhou.aliyuncs.com/example3.jpg</a></para>
                /// </summary>
                [NameInMap("BackImageUrl")]
                [Validation(Required=false)]
                public string BackImageUrl { get; set; }

                /// <summary>
                /// <para>The date of birth.</para>
                /// 
                /// <b>Example:</b>
                /// <para>19900101</para>
                /// </summary>
                [NameInMap("Birth")]
                [Validation(Required=false)]
                public string Birth { get; set; }

                /// <summary>
                /// <para>The end date of the ID card validity period. Format: yyyymmdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20201101</para>
                /// </summary>
                [NameInMap("EndDate")]
                [Validation(Required=false)]
                public string EndDate { get; set; }

                /// <summary>
                /// <para>The HTTP or HTTPS URL of the image for the front side of the ID card. The URL is valid for 5 minutes. Store the image in your own storage to prevent usage issues.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://image-demo.img-cn-hangzhou.aliyuncs.com/example2.jpg">http://image-demo.img-cn-hangzhou.aliyuncs.com/example2.jpg</a></para>
                /// </summary>
                [NameInMap("FrontImageUrl")]
                [Validation(Required=false)]
                public string FrontImageUrl { get; set; }

                /// <summary>
                /// <para>The name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ethnicity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Han</para>
                /// </summary>
                [NameInMap("Nationality")]
                [Validation(Required=false)]
                public string Nationality { get; set; }

                /// <summary>
                /// <para>The ID card number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>02343218901123****</para>
                /// </summary>
                [NameInMap("Number")]
                [Validation(Required=false)]
                public string Number { get; set; }

                /// <summary>
                /// <para>The start date of the ID card validity period. Format: yyyymmdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20201101</para>
                /// </summary>
                [NameInMap("StartDate")]
                [Validation(Required=false)]
                public string StartDate { get; set; }

            }

            /// <summary>
            /// <para>The name, which corresponds to the <b>Name</b> request parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("IdCardName")]
            [Validation(Required=false)]
            public string IdCardName { get; set; }

            /// <summary>
            /// <para>The ID card number, which corresponds to the <b>IdCardNumber</b> request parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>02343218901123****</para>
            /// </summary>
            [NameInMap("IdCardNumber")]
            [Validation(Required=false)]
            public string IdCardNumber { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>04F0F334-1335-436C-A1D7-6C044FE73368</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The authentication status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: The authentication is passed.</description></item>
        /// <item><description><b>2</b> to <b>n</b>: The authentication fails due to various reasons. For detailed descriptions, see <b>Authentication status description</b> below.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("VerifyStatus")]
        [Validation(Required=false)]
        public int? VerifyStatus { get; set; }

        /// <summary>
        /// <para>The token for this authentication. It is used to link various APIs in the authentication request and is valid for 30 minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c302c0797679457685410ee51a5ba375</para>
        /// </summary>
        [NameInMap("VerifyToken")]
        [Validation(Required=false)]
        public string VerifyToken { get; set; }

    }

}
