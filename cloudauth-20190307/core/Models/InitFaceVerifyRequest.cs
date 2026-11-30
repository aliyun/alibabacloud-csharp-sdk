// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class InitFaceVerifyRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable strict face quality detection in the SDK. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Y</b>: Enabled.</para>
        /// </description></item>
        /// <item><description><para><b>N</b> (default): Disabled.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If this parameter is enabled, the SDK must integrate the <a href="https://www.alibabacloud.com/help/en/id-verification/financial-grade-id-verification/description-of-sdk-package-clipping">strict face quality detection module</a>. Affected by strict quality detection, the success rate of face scanning may decrease.</description></item>
        /// <item><description>Only Android SDK 2.3.24 and later are supported.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>N</para>
        /// </summary>
        [NameInMap("AppQualityCheck")]
        [Validation(Required=false)]
        public string AppQualityCheck { get; set; }

        /// <summary>
        /// <para>The user authorization ID. The maximum length is 64 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>92d46b9e9e2d703f2897f350d5bd4149</para>
        /// </summary>
        [NameInMap("AuthId")]
        [Validation(Required=false)]
        public string AuthId { get; set; }

        /// <summary>
        /// <para>The date of birth on the ID document.</para>
        /// <para>This field is required when the <b>CertType</b> parameter is set to <b>PASSPORT</b> and the <b>Mode</b> parameter is set to <b>3</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1993-10-10</para>
        /// </summary>
        [NameInMap("Birthday")]
        [Validation(Required=false)]
        public string Birthday { get; set; }

        /// <summary>
        /// <para>The security token that you generate to prevent duplicate and tampered requests.</para>
        /// <para>If this parameter is specified, the <b>CallbackToken</b> field is displayed in the callback URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NMjvQanQgplBSaEI0sL86WnQplB</para>
        /// </summary>
        [NameInMap("CallbackToken")]
        [Validation(Required=false)]
        public string CallbackToken { get; set; }

        /// <summary>
        /// <para>The callback URL for authentication result notifications. By default, the callback request method is GET. The callback URL must start with <c>https</c>. After the authentication is completed, the platform calls this URL and automatically appends the <c>certifyId</c> and <c>passed</c> fields. The value of the <c>passed</c> field is the subcode. Example: <c>https://www.aliyun.com?callbackToken=1000004826&amp;certifyId=shaxxxx&amp;passed=200.</c></para>
        /// <notice>
        /// 
        /// <list type="bullet">
        /// <item><description>The callback is triggered only when the authentication is completed, regardless of whether it passes or fails. If the authentication is abandoned, breaks abnormally, or is not performed, no notification is sent. We recommend that you invoke the query operation to obtain the authentication details if needed after you receive the callback notification.</description></item>
        /// <item><description>The accessibility of this URL is verified before the API operation is invoked. If the URL does not support public network access, a 401 error is returned.</description></item>
        /// <item><description>The API operation must return HTTP status code 200 after the callback. Otherwise, a retry is triggered, and two callbacks are made within 3 seconds.</description></item>
        /// </list>
        /// </notice>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyun.com">https://www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("CallbackUrl")]
        [Validation(Required=false)]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the camera selection feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Y</b>: Enabled.</para>
        /// </description></item>
        /// <item><description><para><b>N</b> (default): Disabled.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This feature takes effect only in the PC integration mode. After it is enabled, users can select a camera for authentication.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>N</para>
        /// </summary>
        [NameInMap("CameraSelection")]
        [Validation(Required=false)]
        public string CameraSelection { get; set; }

        /// <summary>
        /// <para>The real name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhang San</para>
        /// </summary>
        [NameInMap("CertName")]
        [Validation(Required=false)]
        public string CertName { get; set; }

        /// <summary>
        /// <para>The ID document number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>330103xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("CertNo")]
        [Validation(Required=false)]
        public string CertNo { get; set; }

        /// <summary>
        /// <para>The type of the ID document.
        /// Currently, only ID cards are supported. Set the value to IDENTITY_CARD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IDENTITY_CARD</para>
        /// </summary>
        [NameInMap("CertType")]
        [Validation(Required=false)]
        public string CertType { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>Warning: This parameter will be deprecated.</warning></para>
        /// </remarks>
        /// <para>The CertifyId of a previously passed ID Verification session. The photo used in that session is used as the comparison photo.</para>
        /// <remarks>
        /// <para>You can use only one of the following methods to pass the image: FaceContrastPicture, FaceContrastPictureUrl, CertifyId, and OSS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0bfa7c493f850e5178b9f8613634c9xx</para>
        /// </summary>
        [NameInMap("CertifyId")]
        [Validation(Required=false)]
        public string CertifyId { get; set; }

        /// <summary>
        /// <para>The type of the returned <b>CertifyUrl</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>L</b>: Original long URL.</para>
        /// </description></item>
        /// <item><description><para><b>S</b> (default): Short URL.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>L</para>
        /// </summary>
        [NameInMap("CertifyUrlStyle")]
        [Validation(Required=false)]
        public string CertifyUrlStyle { get; set; }

        /// <summary>
        /// <para>The device type for the Web SDK. Valid values: <b>WEB</b> and <b>H5</b>.</para>
        /// <remarks>
        /// <para>Only Web SDK device types are supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>WEB</para>
        /// </summary>
        [NameInMap("CertifyUrlType")]
        [Validation(Required=false)]
        public string CertifyUrlType { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow face image cropping. By default, cropping is not allowed.</para>
        /// <list type="bullet">
        /// <item><description><para>T: Cropping is allowed.</para>
        /// </description></item>
        /// <item><description><para>F: Cropping is not allowed.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If the requested image is not collected by the standard liveness detection SDK, we recommend that you allow face image cropping. After this feature is enabled, the requested image is cropped and corrected before the request is sent to the service.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>T</para>
        /// </summary>
        [NameInMap("Crop")]
        [Validation(Required=false)]
        public string Crop { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow album upload. Valid values: Y and N. Default value: N.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableAlbumUpload")]
        [Validation(Required=false)]
        public string EnableAlbumUpload { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the beauty filter. Valid values: Y and N.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableBeauty")]
        [Validation(Required=false)]
        public string EnableBeauty { get; set; }

        /// <summary>
        /// <para>Specifies if speech synthesis is enabled for H5 willingness authentication. Valid values: Y and N. Default value: Y.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("EnableTts")]
        [Validation(Required=false)]
        public string EnableTts { get; set; }

        /// <summary>
        /// <para>The encryption algorithm. Currently, only the SM2 algorithm is supported.</para>
        /// <para>After encrypted transmission is enabled, you must pass the encrypted CertName and CertNo. For more information about how to encrypt parameters, see <a href="https://www.alibabacloud.com/help/en/id-verification/financial-grade-id-verification/description-of-parameter-encryption#task-2229332">Parameter encryption description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SM2</para>
        /// </summary>
        [NameInMap("EncryptType")]
        [Validation(Required=false)]
        public string EncryptType { get; set; }

        /// <summary>
        /// <para>The Base64-encoded string of the photo.</para>
        /// <remarks>
        /// <para>You can use only one of the following methods to pass the image: FaceContrastPicture, FaceContrastPictureUrl, CertifyId, and OSS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>/9j/4AAQSkZJRgABAQAASxxxxxxx</para>
        /// </summary>
        [NameInMap("FaceContrastPicture")]
        [Validation(Required=false)]
        public string FaceContrastPicture { get; set; }

        /// <summary>
        /// <para>The URL of the photo in OSS. Currently, only authorized OSS photo URLs are supported.</para>
        /// <remarks>
        /// <para>You can use only one of the following methods to pass the image: FaceContrastPicture, FaceContrastPictureUrl, CertifyId, and OSS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg">https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg</a></para>
        /// </summary>
        [NameInMap("FaceContrastPictureUrl")]
        [Validation(Required=false)]
        public string FaceContrastPictureUrl { get; set; }

        /// <summary>
        /// <para>The type of the Device Assistant tag. Valid value: <b>DeviceRisk</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Outputting Device Assistant tags incurs additional fees. For more information, see <a href="https://www.alibabacloud.com/help/en/id-verification/financial-grade-id-verification/face-guard">Paid value-added services</a>.</description></item>
        /// <item><description>If you do not need to output Device Assistant tags, you can leave this parameter empty or do not pass it.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DeviceRisk</para>
        /// </summary>
        [NameInMap("FaceGuardOutput")]
        [Validation(Required=false)]
        public string FaceGuardOutput { get; set; }

        /// <summary>
        /// <para>Specifies whether to display the I Have Completed Authentication button on the H5 downgrade page after authentication is completed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Y</b>: Enabled.</description></item>
        /// <item><description><b>N</b> (default): Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("H5DegradeConfirmBtn")]
        [Validation(Required=false)]
        public string H5DegradeConfirmBtn { get; set; }

        /// <summary>
        /// <para>The IP address of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>114.xxx.xxx.xxx</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>The Metainfo environment parameter. You must obtain this parameter by using the client SDK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;zimVer&quot;:&quot;3.0.0&quot;,&quot;appVersion&quot;: &quot;1&quot;,&quot;bioMetaInfo&quot;: &quot;4.1.0:11501568,0&quot;,&quot;appName&quot;: &quot;com.aliyun.antcloudauth&quot;,&quot;deviceType&quot;: &quot;ios&quot;,&quot;osVersion&quot;: &quot;iOS 10.3.2&quot;,&quot;apdidToken&quot;: &quot;&quot;,&quot;deviceModel&quot;: &quot;iPhone9,1&quot;}</para>
        /// </summary>
        [NameInMap("MetaInfo")]
        [Validation(Required=false)]
        public string MetaInfo { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>130xxxxxxxx</para>
        /// </summary>
        [NameInMap("Mobile")]
        [Validation(Required=false)]
        public string Mobile { get; set; }

        /// <summary>
        /// <para>The method to obtain the NFC verification elements of a passport. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>1</b>: User input. The end user manually enters the ID document element information by using the UI provided by the Alibaba Cloud SDK.</para>
        /// </description></item>
        /// <item><description><para><b>3</b>: External parameter input. The ID document element information is passed from external sources.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>When the NFC decoder decrypts the encrypted information of the passport chip, it needs to obtain three passport elements: name, date of birth, and expiration date.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The liveness detection type. Valid values:</para>
        /// <remarks>
        /// <para>Only the following liveness detection types are supported. Custom actions or combinations are not supported.</para>
        /// </remarks>
        /// <para>Note
        /// Only the following liveness detection types are supported. Custom actions or combinations are not supported.</para>
        /// <list type="bullet">
        /// <item><description><para><b>LIVENESS</b> (default): Blinking.</para>
        /// </description></item>
        /// <item><description><para><b>PHOTINUS_LIVENESS</b>: Blinking and colorful light.</para>
        /// </description></item>
        /// <item><description><para><b>MULTI_ACTION</b>: Blinking and head turning (the order of blinking and head turning is random).</para>
        /// </description></item>
        /// <item><description><para><b>MOVE_ACTION</b> (recommended): Moving closer and farther, and blinking.</para>
        /// </description></item>
        /// <item><description><para><b>MOVE_PHOTINUS</b>: Moving closer and farther, and colorful light.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><b>The default liveness detection type</b> is supported in the following SDK versions:<list type="bullet">
        /// <item><description>Android SDK 1.2.6 and later</description></item>
        /// <item><description>iOS SDK 1.2.4 and later</description></item>
        /// <item><description>Harmony SDK 1.0.0 and later</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Other types are supported in the latest SDK versions for Android, iOS, and Harmony. We recommend that you integrate the latest SDK version.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MOVE_ACTION</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>Specifies whether to block the request when multiple faces are detected on the terminal. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Y</b>: Blocked. The client prompts the user to scan the face again.</para>
        /// </description></item>
        /// <item><description><para><b>N</b> (default): Not blocked. The largest face in the scanning screen is sent to the server for security detection.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("NeedMultiFaceCheck")]
        [Validation(Required=false)]
        public string NeedMultiFaceCheck { get; set; }

        /// <summary>
        /// <para>The name of the authorized OSS bucket.</para>
        /// <remarks>
        /// <para>You can use only one of the following methods to pass the image: FaceContrastPicture, FaceContrastPictureUrl, CertifyId, and OSS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai-aliyun-cloudauth-xxxxx</para>
        /// </summary>
        [NameInMap("OssBucketName")]
        [Validation(Required=false)]
        public string OssBucketName { get; set; }

        /// <summary>
        /// <para>The name of the object in the authorized OSS bucket.</para>
        /// <remarks>
        /// <para>You can use only one of the following methods to pass the image: FaceContrastPicture, FaceContrastPictureUrl, CertifyId, and OSS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>verify/xxxxx/xxxxxx.jpeg</para>
        /// </summary>
        [NameInMap("OssObjectName")]
        [Validation(Required=false)]
        public string OssObjectName { get; set; }

        /// <summary>
        /// <para>The unique identifier of the merchant request.</para>
        /// <para>The value is a 32-character alphanumeric string. The first few characters are a custom abbreviation of the merchant, the middle part can be a time period, and the last part can be a random or incremental sequence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e0c34a77f5ac40a5aa5e6ed20c353888</para>
        /// </summary>
        [NameInMap("OuterOrderNo")]
        [Validation(Required=false)]
        public string OuterOrderNo { get; set; }

        /// <summary>
        /// <para>The downgrade configuration when WebRTC or WebAssembly is incompatible during mobile H5 authentication.</para>
        /// <list type="bullet">
        /// <item><description><para><b>keep</b>: Downgrade is not supported. The result is directly returned.</para>
        /// </description></item>
        /// <item><description><para><b>url</b> (default): Downgrade is supported. The authentication URL is returned. The user can use this URL to open or switch browsers for authentication.</para>
        /// </description></item>
        /// <item><description><para><b>video</b>: Downgrade is supported. The system camera is used to record a 3- to 5-second blinking video for authentication.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>When the downgrade mode is set to video, the following features become invalid and product security is reduced. We recommend that you configure this mode only for secure scenarios.</para>
        /// <list type="bullet">
        /// <item><description>The liveness detection type setting does not take effect.</description></item>
        /// <item><description>The video evidence feature (VideoEvidence) is not supported.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>url</para>
        /// </summary>
        [NameInMap("ProcedurePriority")]
        [Validation(Required=false)]
        public string ProcedurePriority { get; set; }

        /// <summary>
        /// <para>The fixed value. The value of this parameter varies based on the product solution:</para>
        /// <list type="bullet">
        /// <item><description>APP authentication solution: Set the value to ID_PRO.</description></item>
        /// <item><description>Face liveness verification solution: Set the value to PV_FV.</description></item>
        /// <item><description>Liveness detection solution: Set the value to LR_FR.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ID_PRO</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the rare character mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Y</b>: Enabled. Before authentication, an information input box appears. The user must enter the name with rare characters and the ID card number, and agree to the agreement before starting the authentication process.</para>
        /// </description></item>
        /// <item><description><para><b>N</b> (default): Disabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("RarelyCharacters")]
        [Validation(Required=false)]
        public string RarelyCharacters { get; set; }

        /// <summary>
        /// <para>Specifies whether to read the photo on the ID document. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Y</b>: Read.</para>
        /// </description></item>
        /// <item><description><para><b>N</b>: Do not read.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If the face photo on the ID document is required in subsequent authentication steps, we recommend that you set this parameter to Y.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("ReadImg")]
        [Validation(Required=false)]
        public string ReadImg { get; set; }

        /// <summary>
        /// <para>The number of retries for willingness authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("RetryCount")]
        [Validation(Required=false)]
        public string RetryCount { get; set; }

        /// <summary>
        /// <para>The H5 retry mode for willingness authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RETRY_CURRENT</para>
        /// </summary>
        [NameInMap("RetryMode")]
        [Validation(Required=false)]
        public string RetryMode { get; set; }

        /// <summary>
        /// <para>The destination URL to which the user is redirected after the authentication process on the merchant&quot;s business page.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com">www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("ReturnUrl")]
        [Validation(Required=false)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// <para>The ID of the authentication scenario.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000006</para>
        /// </summary>
        [NameInMap("SceneId")]
        [Validation(Required=false)]
        public long? SceneId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the strict answer matching mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("StrictAnswerMatch")]
        [Validation(Required=false)]
        public string StrictAnswerMatch { get; set; }

        /// <summary>
        /// <para>The age-friendly configuration parameter. This parameter takes effect for each authentication request. You can select different parameters for each authentication request based on the business property, customer distribution, and operation attributes of your app, including the following options. Default value: 0.</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Disabled. The age-friendly pattern is not enabled for the current authentication request.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: Enabled. The age-friendly pattern is enabled for the current authentication request.</para>
        /// </description></item>
        /// <item><description><para><b>2</b>: User selection.</para>
        /// </description></item>
        /// </list>
        /// <para>End users can select the authentication pattern. The product guide page provides two authentication entries: Start Authentication and Senior pattern. When a user selects Senior pattern, the system enters the age-friendly pattern.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The age-friendly parameter takes effect only when the liveness detection type <b>Model</b> is set to <b>LIVENESS</b> or <b>MULTI_ACTION</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SuitableType")]
        [Validation(Required=false)]
        public string SuitableType { get; set; }

        /// <summary>
        /// <para>The URL of the UI configuration file.</para>
        /// <para>For the complete configuration, see <a href="https://www.alibabacloud.com/help/en/id-verification/financial-grade-id-verification/web-sdk-ui-custom-configuration-description">Web SDK UI custom configuration</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("UiCustomUrl")]
        [Validation(Required=false)]
        public string UiCustomUrl { get; set; }

        /// <summary>
        /// <para>The custom user ID in the customer&quot;s business system. Make sure that the ID is unique.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The expiration date of the ID document.</para>
        /// <para>This field is required when the <b>CertType</b> parameter is set to <b>PASSPORT</b> and the <b>Mode</b> parameter is set to <b>3</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2039-06-10</para>
        /// </summary>
        [NameInMap("ValidityDate")]
        [Validation(Required=false)]
        public string ValidityDate { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable video evidence. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Enabled.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): Disabled.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Because video files are large, the system drops video files to prioritize the transmission of necessary authentication images when the network is unstable. We recommend that you set video evidence as a weak dependency in your business.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("VideoEvidence")]
        [Validation(Required=false)]
        public string VideoEvidence { get; set; }

        /// <summary>
        /// <para>The custom answers for the Q&amp;A mode in willingness authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;I agree&quot;]</para>
        /// </summary>
        [NameInMap("VoluntaryCustomizedAnswers")]
        [Validation(Required=false)]
        public string VoluntaryCustomizedAnswers { get; set; }

        /// <summary>
        /// <para>The custom willingness content. This parameter is required when personalized settings are enabled. The value is a JSON string of a string list.</para>
        /// <list type="bullet">
        /// <item><description><para>Read-after-me scenario: The content cannot exceed 60 Chinese characters (excluding punctuation marks), and the list contains only one element.</para>
        /// </description></item>
        /// <item><description><para>Q&amp;A scenario: You can configure up to three questions. Each question cannot exceed 30 Chinese characters, and each question is an element in the list.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;I, Mr. Wang, agree to the *** agreement.&quot;]</para>
        /// </summary>
        [NameInMap("VoluntaryCustomizedContent")]
        [Validation(Required=false)]
        public string VoluntaryCustomizedContent { get; set; }

    }

}
