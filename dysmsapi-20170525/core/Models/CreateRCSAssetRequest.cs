// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateRCSAssetRequest : TeaModel {
        /// <summary>
        /// <para>The OSS key of the asset file. After you obtain the OSS configurations by calling the GetOSSInfoForUploadFile operation and upload the file directly to OSS, pass the returned ossKey value. This parameter is required and can be up to 512 characters in length.</para>
        /// <para>For more information about how to upload a file to OSS and obtain the AssetFileOssKey, see <a href="https://www.alibabacloud.com/help/en/sms/upload-files-through-oss">Upload files to OSS</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>media/image_20260101.jpg</para>
        /// </summary>
        [NameInMap("AssetFileOssKey")]
        [Validation(Required=false)]
        public string AssetFileOssKey { get; set; }

        /// <summary>
        /// <para>The type of the asset file. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Image. Supported formats include JPG, JPEG, PNG, BMP, and GIF. The maximum size is 20 MB.</description></item>
        /// <item><description><b>2</b>: Audio. Supported formats include AMR, MP3, M4A, and AAC. The maximum size is 20 MB.</description></item>
        /// <item><description><b>3</b>: Video. Supported formats include 3GP, MP4, and WEBM. The maximum size is 20 MB.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AssetFileType")]
        [Validation(Required=false)]
        public long? AssetFileType { get; set; }

        /// <summary>
        /// <para>The signature name. This parameter is required and can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The OSS key of the thumbnail file. This parameter is optional for images, but required for audio and video files. Supported formats include JPG, JPEG, PNG, and BMP. The maximum size is 64 KB. The value can be up to 512 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>media/thumb_20260101.jpg</para>
        /// </summary>
        [NameInMap("ThumbnailFileOssKey")]
        [Validation(Required=false)]
        public string ThumbnailFileOssKey { get; set; }

    }

}
