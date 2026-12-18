// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class ListDiskPoolsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of DiskPool instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("DiskPools")]
        [Validation(Required=false)]
        public List<ListDiskPoolsResponseBodyDiskPools> DiskPools { get; set; }
        public class ListDiskPoolsResponseBodyDiskPools : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud account ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1295858888******</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public string AliUid { get; set; }

            /// <summary>
            /// <para>The automatic expansion policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("AutoResizePolicy")]
            [Validation(Required=false)]
            public string AutoResizePolicy { get; set; }

            /// <summary>
            /// <para>The performance density, which is the throughput provisioned per GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1</para>
            /// </summary>
            [NameInMap("BpsPerGb")]
            [Validation(Required=false)]
            public double? BpsPerGb { get; set; }

            /// <summary>
            /// <para>The capacity of the DiskPool in GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10240</para>
            /// </summary>
            [NameInMap("CapacityGb")]
            [Validation(Required=false)]
            public long? CapacityGb { get; set; }

            /// <summary>
            /// <para>The creation timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("CreateAt")]
            [Validation(Required=false)]
            public long? CreateAt { get; set; }

            /// <summary>
            /// <para>The release timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("DeleteAt")]
            [Validation(Required=false)]
            public long? DeleteAt { get; set; }

            /// <summary>
            /// <para>The number of created cloud disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DeviceCreatedCount")]
            [Validation(Required=false)]
            public long? DeviceCreatedCount { get; set; }

            /// <summary>
            /// <para>The total capacity of the created cloud disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("DeviceCreatedSizeGb")]
            [Validation(Required=false)]
            public long? DeviceCreatedSizeGb { get; set; }

            /// <summary>
            /// <para>Currently unused.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("DeviceUsedSizeBytes")]
            [Validation(Required=false)]
            public long? DeviceUsedSizeBytes { get; set; }

            /// <summary>
            /// <para>The cloud disk category. Valid values:</para>
            /// <para>cloud_agentic_disk: Agentic Disk.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_agentic_disk</para>
            /// </summary>
            [NameInMap("DiskCategory")]
            [Validation(Required=false)]
            public string DiskCategory { get; set; }

            /// <summary>
            /// <para>The ID of the DiskPool instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dp-xxxx</para>
            /// </summary>
            [NameInMap("DiskPoolId")]
            [Validation(Required=false)]
            public string DiskPoolId { get; set; }

            /// <summary>
            /// <para>The name of the DiskPool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DiskPoolName")]
            [Validation(Required=false)]
            public string DiskPoolName { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable automatic capacity expansion. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAutoExpand")]
            [Validation(Required=false)]
            public bool? EnableAutoExpand { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable automatic scale-in for the cluster. Default value: false. This parameter cannot be modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableAutoShrink")]
            [Validation(Required=false)]
            public bool? EnableAutoShrink { get; set; }

            /// <summary>
            /// <para>The timestamp of the last expansion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("LastResizeAt")]
            [Validation(Required=false)]
            public long? LastResizeAt { get; set; }

            /// <summary>
            /// <para>The modification timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("ModifyAt")]
            [Validation(Required=false)]
            public long? ModifyAt { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The status of the DiskPool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The DiskPool type. Valid values:</para>
            /// <para>Standard: Basic. Default value: Standard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Standard</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The timestamp of the type change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797584227</para>
            /// </summary>
            [NameInMap("TypeChangedAt")]
            [Validation(Required=false)]
            public long? TypeChangedAt { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai-f</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results returned for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The query token. The value is the NextToken value returned by the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NextToken</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID. This ID is returned regardless of whether the API call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAA478A0-BEE6-1D42-BEB6-A9CFEAD6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
