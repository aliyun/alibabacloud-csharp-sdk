// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CreateDashboardSourceUploadRequest : TeaModel {
        /// <summary>
        /// <para>The type of the Object Storage Service (OSS) upload endpoint. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PUBLIC: the public endpoint. This is the default value.</description></item>
        /// <item><description>VPC: the VPC endpoint on the Alibaba Cloud internal network.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>The purpose of the uploaded file. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SOURCE: the authoring source JSON file. This is the default value. The maximum size is 2 MiB. The file name is source.json and the media type is application/json.</description></item>
        /// <item><description>THUMBNAIL: the WebP thumbnail of the dashboard. The maximum size is 512 KiB. The file name is thumbnail.webp and the media type is image/webp.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SOURCE</para>
        /// </summary>
        [NameInMap("Purpose")]
        [Validation(Required=false)]
        public string Purpose { get; set; }

        /// <summary>
        /// <para>The exact size in bytes of the envelope JSON file to be uploaded. Valid values: 1 to 2097152 (2 MiB). The actual size of the uploaded file must strictly match this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2048</para>
        /// </summary>
        [NameInMap("SizeBytes")]
        [Validation(Required=false)]
        public int? SizeBytes { get; set; }

    }

}
