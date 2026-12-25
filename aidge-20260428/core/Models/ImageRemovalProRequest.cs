// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class ImageRemovalProRequest : TeaModel {
        /// <summary>
        /// <para>This parameter is only available for the synchronous API. Specifies whether to invoke the API asynchronously. If this parameter is not specified or is set to false, a synchronous call is made. If this parameter is set to true, an asynchronous call is made.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Async")]
        [Validation(Required=false)]
        public bool? Async { get; set; }

        /// <summary>
        /// <para>The URL of the original image. The image must be in JPG, JPEG, PNG, BMP, or WEBP format.   </para>
        /// <list type="bullet">
        /// <item><description>Synchronous mode: The resolution ranges from 256×256 to 3000×3000 pixels, and the file size is up to 10 MB.   </description></item>
        /// <item><description>Asynchronous mode: The resolution is 256×256 pixels or larger, the long side is up to 1920 pixels, the short side is up to 1080 pixels, and the file size is up to 5 MB.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;<a href="https://ae01.alicdn.com/kf/S342f0070dc9f4be09a6cbed34e90dc8fs.jpg">https://ae01.alicdn.com/kf/S342f0070dc9f4be09a6cbed34e90dc8fs.jpg</a>&quot;</para>
        /// </summary>
        [NameInMap("ImageUrl")]
        [Validation(Required=false)]
        public string ImageUrl { get; set; }

        /// <summary>
        /// <para>Valid values: lite and plus. Default value: lite. In lite mode, elements in the image are directly removed without user specification. The Prompt parameter is only used in plus mode, where users can specify the image content to protect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>plus</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>In plus mode, this parameter specifies the image content to protect. Example: &quot;Protect the size ruler and size codes, and protect all non-brand logo text on the product.&quot;</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a prompt</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

    }

}
