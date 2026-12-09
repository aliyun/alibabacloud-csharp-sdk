// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class FaceSearchAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The codes of the face databases created in the console. You can query up to 10 face databases at a time. Separate multiple face database codes with commas.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>shopk1ixr2</para>
        /// </summary>
        [NameInMap("FaceGroupCodes")]
        [Validation(Required=false)]
        public string FaceGroupCodes { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the face quality check feature. By default, this feature is disabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>N: disabled</description></item>
        /// <item><description>Y: enabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("FaceQualityCheck")]
        [Validation(Required=false)]
        public string FaceQualityCheck { get; set; }

        /// <summary>
        /// <para>The custom user identifier defined by the merchant, or other identifiers that can identify the user, such as a phone number or email address. Desensitize or hash this field in advance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("MerchantUserId")]
        [Validation(Required=false)]
        public string MerchantUserId { get; set; }

        /// <summary>
        /// <para>The number of faces to return when multiple faces exceed the matching threshold.</para>
        /// <list type="bullet">
        /// <item><description>Default value: 1.</description></item>
        /// <item><description>Maximum value: 5.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ReturnFaces")]
        [Validation(Required=false)]
        public string ReturnFaces { get; set; }

        /// <summary>
        /// <para>The Base64-encoded string of the image. If you pass the face image as a Base64-encoded string, check the image size and do not upload oversized images.</para>
        /// 
        /// <b>Example:</b>
        /// <para>base64</para>
        /// </summary>
        [NameInMap("SourceFacePicture")]
        [Validation(Required=false)]
        public string SourceFacePicture { get; set; }

        /// <summary>
        /// <para>The file stream of the face image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InputStream</para>
        /// </summary>
        [NameInMap("SourceFacePictureFile")]
        [Validation(Required=false)]
        public Stream SourceFacePictureFileObject { get; set; }

        /// <summary>
        /// <para>The URL of the face image. The URL must be a publicly accessible HTTPS link.</para>
        /// 
        /// <b>Example:</b>
        /// <para>https://***face1.jpeg</para>
        /// </summary>
        [NameInMap("SourceFacePictureUrl")]
        [Validation(Required=false)]
        public string SourceFacePictureUrl { get; set; }

    }

}
