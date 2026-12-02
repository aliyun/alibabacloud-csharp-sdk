// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class ModifyCloudDrivePermissionRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the enterprise cloud disk.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+cds-60911*****</para>
        /// </summary>
        [NameInMap("CdsId")]
        [Validation(Required=false)]
        public string CdsId { get; set; }

        /// <summary>
        /// <para>The IDs of the terminal users who have only download permissions. These users can only download files from the enterprise cloud disk to on-premises devices and cannot upload files from on-premises devices to the enterprise cloud disk.</para>
        /// </summary>
        [NameInMap("DownloadEndUserIds")]
        [Validation(Required=false)]
        public List<string> DownloadEndUserIds { get; set; }

        /// <summary>
        /// <para>The IDs of the terminal users who have both upload and download permissions. These users can download files from the enterprise cloud disk to on-premises devices and upload files from on-premises devices to the enterprise cloud disk.</para>
        /// </summary>
        [NameInMap("DownloadUploadEndUserIds")]
        [Validation(Required=false)]
        public List<string> DownloadUploadEndUserIds { get; set; }

        /// <summary>
        /// <para>The IDs of the terminal users who have neither upload nor download permissions. These users cannot download files from the enterprise cloud disk to on-premises devices or upload files from on-premises devices to the enterprise cloud disk.</para>
        /// </summary>
        [NameInMap("NoDownloadNoUploadEndUserIds")]
        [Validation(Required=false)]
        public List<string> NoDownloadNoUploadEndUserIds { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://help.aliyun.com/document_detail/196646.html">DescribeRegions</a> operation to query the regions supported by Elastic Desktop Service.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
