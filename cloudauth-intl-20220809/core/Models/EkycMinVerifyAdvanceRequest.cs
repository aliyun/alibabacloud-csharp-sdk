// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class EkycMinVerifyAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The UNIX timestamp in seconds when the user agreed to share data with the official database. Ensure that a valid timestamp is provided. This parameter is required when Authorize is set to T and DocType is set to IDN01001.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1797653884</para>
        /// </summary>
        [NameInMap("AuthorizationTime")]
        [Validation(Required=false)]
        public string AuthorizationTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable verification against authoritative data sources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>T: Enable.</description></item>
        /// <item><description>F: Disable. This is the default value.
        /// Description:</description></item>
        /// <item><description>Applicable ID document types: Chinese resident identity card (CHN01001) and Indonesian ID card (IDN01001). Verification against the Indonesian data source takes effect only when the call node is in the Indonesia region.</description></item>
        /// <item><description>Data transmission declaration: Enabling this parameter indicates that you agree to transmit the user&quot;s name and ID document number to the authoritative data source in the Chinese mainland or Indonesia for consistency verification.</description></item>
        /// <item><description>Additional fees: Calls to authoritative data sources incur additional fees. For more information, see Billing overview.</description></item>
        /// <item><description>Performance impact: After this parameter is enabled, the response time for Chinese mainland ID cards increases by about 1 to 2 seconds, and the response time for Indonesian ID cards increases by about 10 to 30 seconds. Adjust the timeout settings accordingly.</description></item>
        /// <item><description>Verification result: If the verification fails, SubCode returns 202, 207, 214, 215, 216, 217, or other values. For more information, see the description of Result.SubCode authentication result subcodes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>T</para>
        /// </summary>
        [NameInMap("Authorize")]
        [Validation(Required=false)]
        public string Authorize { get; set; }

        /// <summary>
        /// <para>[OCR configuration] The type of the ID document. Three input methods are supported:</para>
        /// <ol>
        /// <item><description>Specify a country or region: Pass a three-letter country encoding. The system automatically categorizes and recognizes the supported ID document types within this scope. Upon successful recognition, the specific ID document encoding (such as CHN, HKG, or GLB) is returned. For country encodings, see Country code abbreviations.</description></item>
        /// <item><description>Specify a country or region and an ID document category: Pass a three-letter country encoding followed by a two-digit ID document category number (such as MYS01) for automatic categorization and recognition. For ID document category encodings, see ID document type codes.</description></item>
        /// <item><description>Specify an exact ID document: Pass an 8-digit exact ID document encoding (a three-letter country encoding followed by a five-digit ID document number, such as CHN01001 for a Chinese mainland ID card or IDN01001 for an Indonesian ID card) to accurately recognize whether the ID document meets expectations. For ID document encodings, see the ID document encoding lookup table.
        /// Important: Due to regional model limitations, the ID document types supported for recognition vary by region:</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description>Singapore and Hong Kong (China) regions: Support the recognition of ID documents listed in the ID document encoding lookup table.</description></item>
        /// <item><description>Indonesia region: Supports only Indonesian ID cards and global passports (IDN01001 and GLB03002).</description></item>
        /// <item><description>Malaysia region: Supports only Malaysian ID documents and global passports (MYS01001 to MYS01005, and GLB03002).</description></item>
        /// <item><description>The Indonesia and Malaysia regions do not support the automatic categorization patterns (Methods 1 and 2).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PHL01001</para>
        /// </summary>
        [NameInMap("DocType")]
        [Validation(Required=false)]
        public string DocType { get; set; }

        /// <summary>
        /// <para>The email address of the user. This parameter is required when Authorize is set to T and DocType is set to IDN01001. The value must be a valid email address.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:user@example.com">user@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>[Face verification configuration] Specifies whether to return additional face attributes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Y: Return.</description></item>
        /// <item><description>N: Do not return. This is the default value.
        /// For the output result, see Result.ExtFaceInfo.faceAttributeInfo.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>N</para>
        /// </summary>
        [NameInMap("FaceAttributeCheck")]
        [Validation(Required=false)]
        public string FaceAttributeCheck { get; set; }

        /// <summary>
        /// <para>The Base64-encoded face photo. Specify only one of FacePicture, FacePictureUrl, and FacePictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>base64</para>
        /// </summary>
        [NameInMap("FacePicture")]
        [Validation(Required=false)]
        public string FacePicture { get; set; }

        /// <summary>
        /// <para>The file path of the face photo. You can obtain the file path by using the OpenAPI file upload feature. Specify only one of FacePicture, FacePictureUrl, and FacePictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InputStream</para>
        /// </summary>
        [NameInMap("FacePictureFile")]
        [Validation(Required=false)]
        public Stream FacePictureFileObject { get; set; }

        /// <summary>
        /// <para>The URL of the face photo. The URL must be an image address that allows public network access. Specify only one of FacePicture, FacePictureUrl, and FacePictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://digital-face-prod8.oss-cn-hangzhou.aliyuncs.com/1669520556530-expo/default/face/20221127114236530_w3kx2e6t.jpg">https://digital-face-prod8.oss-cn-hangzhou.aliyuncs.com/1669520556530-expo/default/face/20221127114236530_w3kx2e6t.jpg</a></para>
        /// </summary>
        [NameInMap("FacePictureUrl")]
        [Validation(Required=false)]
        public string FacePictureUrl { get; set; }

        /// <summary>
        /// <para>[Face verification configuration] Specifies whether to enable face quality check for the uploaded photo. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable.</description></item>
        /// <item><description>N: Disable. This is the default value.
        /// If enabled, unqualified face photos are directly blocked, and an UnqualifiedPhoto error is returned without billing. This parameter checks only the face photo. The ID document quality is determined during the ID document check phase.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("FaceQualityCheck")]
        [Validation(Required=false)]
        public string FaceQualityCheck { get; set; }

        /// <summary>
        /// <para>The Base64-encoded image of the portrait side of the ID document. Specify only one of IdOcrPicture, IdOcrPictureUrl, and IdOcrPictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>base64</para>
        /// </summary>
        [NameInMap("IdOcrPicture")]
        [Validation(Required=false)]
        public string IdOcrPicture { get; set; }

        /// <summary>
        /// <para>The file path of the image for the portrait side of the ID document. You can obtain the file path by using the OpenAPI file upload feature. Specify only one of IdOcrPicture, IdOcrPictureUrl, and IdOcrPictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InputStream</para>
        /// </summary>
        [NameInMap("IdOcrPictureFile")]
        [Validation(Required=false)]
        public Stream IdOcrPictureFileObject { get; set; }

        /// <summary>
        /// <para>The URL of the image for the portrait side of the ID document. The URL must be an image address that allows public network access. Specify only one of IdOcrPicture, IdOcrPictureUrl, and IdOcrPictureFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://digital-cardocr-prod8.oss-cn-hangzhou.aliyuncs.com/1669520556530-expo/default/face/20221127114236530_w3kx2e6t.jpg">https://digital-cardocr-prod8.oss-cn-hangzhou.aliyuncs.com/1669520556530-expo/default/face/20221127114236530_w3kx2e6t.jpg</a></para>
        /// </summary>
        [NameInMap("IdOcrPictureUrl")]
        [Validation(Required=false)]
        public string IdOcrPictureUrl { get; set; }

        /// <summary>
        /// <para>[OCR configuration] Specifies whether to enable ID document anti-spoofing check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Y: Enable. This is the default value.</description></item>
        /// <item><description>N: Disable.
        /// For the output result, see Result.ExtIdInfo.ocrIdInfoData.01.spoofInfo. If this parameter is set to N, spoofResult returns N and spoofType is empty.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("IdSpoof")]
        [Validation(Required=false)]
        public string IdSpoof { get; set; }

        /// <summary>
        /// <para>[OCR configuration] Specifies whether to enable ID document quality check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Enable strict mode.</description></item>
        /// <item><description>2: Enable loose mode. This is the default value.</description></item>
        /// <item><description>3: Disable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("IdThreshold")]
        [Validation(Required=false)]
        public string IdThreshold { get; set; }

        /// <summary>
        /// <para>The user identifier on the merchant side. The value can be up to 32 characters in length and can contain only letters, digits, underscores (_), and hyphens (-). Desensitize or hash this field in advance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_0001</para>
        /// </summary>
        [NameInMap("MerchantUserId")]
        [Validation(Required=false)]
        public string MerchantUserId { get; set; }

        /// <summary>
        /// <para>The Indonesian mobile phone number. The format is +62 followed by 9 to 11 digits. This parameter is required when Authorize is set to T and DocType is set to IDN01001.</para>
        /// 
        /// <b>Example:</b>
        /// <para>+6281234567890</para>
        /// </summary>
        [NameInMap("Mobile")]
        [Validation(Required=false)]
        public string Mobile { get; set; }

        /// <summary>
        /// <para>[OCR configuration] Specifies whether to return OCR standardized fields. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: No. This is the default value.</description></item>
        /// <item><description>1: Yes.
        /// For the output result, see Result.ExtIdInfo.ocrStandardData. These fields are returned only when the ID document type supports them.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("OcrValueStandard")]
        [Validation(Required=false)]
        public string OcrValueStandard { get; set; }

    }

}
