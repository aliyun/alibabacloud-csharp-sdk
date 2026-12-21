// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class DeepfakeDetectIntlStreamAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The Base64-encoded string of the face image. For videos, pass the data as a stream.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/9j/4AAQSkZJRgABAQAASxxxxxxx</para>
        /// </summary>
        [NameInMap("FaceBase64")]
        [Validation(Required=false)]
        public string FaceBase64 { get; set; }

        /// <summary>
        /// <para>The file stream of the face image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InputStream</para>
        /// </summary>
        [NameInMap("FaceFile")]
        [Validation(Required=false)]
        public Stream FaceFileObject { get; set; }

        /// <summary>
        /// <para>The input type of the face material. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>IMAGE (default): face image.</description></item>
        /// <item><description>VIDEO: face video.</description></item>
        /// </list>
        /// <para>Note
        /// Video processing takes a long time. Set the timeout period to a value greater than 3 seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IMAGE</para>
        /// </summary>
        [NameInMap("FaceInputType")]
        [Validation(Required=false)]
        public string FaceInputType { get; set; }

        /// <summary>
        /// <para>The URL of the face image.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg">https://cn-shanghai-aliyun-cloudauth-xxxxxx.oss-cn-shanghai.aliyuncs.com/verify/xxxxx/xxxxx.jpeg</a></para>
        /// </summary>
        [NameInMap("FaceUrl")]
        [Validation(Required=false)]
        public string FaceUrl { get; set; }

        /// <summary>
        /// <para>The unique identifier of the merchant request. The value is a 32-character alphanumeric string.</para>
        /// <para>The prefix consists of a custom merchant abbreviation, the middle part can contain a timestamp, and the suffix can be a random or incremental sequence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e0c34a***353888</para>
        /// </summary>
        [NameInMap("MerchantBizId")]
        [Validation(Required=false)]
        public string MerchantBizId { get; set; }

        /// <summary>
        /// <para>The product solution to integrate. Valid value: FACE_DEEPFAKE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FACE_DEEPFAKE</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The custom authentication scene ID. You can use this ID to query related records in the console.</para>
        /// <para>The value must be a 10-character string that consists of letters, digits, and underscores.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123****123</para>
        /// </summary>
        [NameInMap("SceneCode")]
        [Validation(Required=false)]
        public string SceneCode { get; set; }

    }

}
