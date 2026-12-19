// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.PaiStudio20220112.Models
{
    public class ListStorageAccessPointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The access point options for the specified role in the target file system.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("AccessPoints")]
        [Validation(Required=false)]
        public List<ListStorageAccessPointsResponseBodyAccessPoints> AccessPoints { get; set; }
        public class ListStorageAccessPointsResponseBodyAccessPoints : TeaModel {
            /// <summary>
            /// <para>The access point ARN returned by NAS, which is the same as AccessPointArn.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:nas:cn-hangzhou:1042612830144667:filesystem/bmcpfs-290tacda0jlotrqhssi:cpfsaccesspoint/ap-2hp2f5qo8qm4hhv5c</para>
            /// </summary>
            [NameInMap("ARN")]
            [Validation(Required=false)]
            public string ARN { get; set; }

            /// <summary>
            /// <para>The full ARN of the access point.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:nas:cn-hangzhou:1042612830144667:filesystem/bmcpfs-290tacda0jlotrqhssi:cpfsaccesspoint/ap-2hp2f5qo8qm4hhv5c</para>
            /// </summary>
            [NameInMap("AccessPointArn")]
            [Validation(Required=false)]
            public string AccessPointArn { get; set; }

            /// <summary>
            /// <para>The access point ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ap-2hp2f5qo8qm4hhv5c</para>
            /// </summary>
            [NameInMap("AccessPointId")]
            [Validation(Required=false)]
            public string AccessPointId { get; set; }

            /// <summary>
            /// <para>Indicates whether the role has write permissions for the access point.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CanWrite")]
            [Validation(Required=false)]
            public bool? CanWrite { get; set; }

            /// <summary>
            /// <para>The time when the NAS resource was created, in UTC ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-29T14:35:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the NAS access point, which is used as the display name of the access point.</para>
            /// 
            /// <b>Example:</b>
            /// <para>training-data</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The file system ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>bmcpfs-290tacda0jlotrqhssi</para>
            /// </summary>
            [NameInMap("FileSystemId")]
            [Validation(Required=false)]
            public string FileSystemId { get; set; }

            /// <summary>
            /// <para>The time when the NAS resource was modified, in UTC ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-29T14:35:01Z</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public string ModifyTime { get; set; }

            /// <summary>
            /// <para>The region to which the access point belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The root directory information of the NAS resource.</para>
            /// </summary>
            [NameInMap("RootDirectory")]
            [Validation(Required=false)]
            public ListStorageAccessPointsResponseBodyAccessPointsRootDirectory RootDirectory { get; set; }
            public class ListStorageAccessPointsResponseBodyAccessPointsRootDirectory : TeaModel {
                /// <summary>
                /// <para>The path of the root directory.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/data</para>
                /// </summary>
                [NameInMap("RootPath")]
                [Validation(Required=false)]
                public string RootPath { get; set; }

                /// <summary>
                /// <para>The status of the root directory. The original NAS value is preserved.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Ready</para>
                /// </summary>
                [NameInMap("RootPathStatus")]
                [Validation(Required=false)]
                public string RootPathStatus { get; set; }

            }

            /// <summary>
            /// <para>The status of the NAS access point. The original value and case are preserved and are not changed based on CanWrite.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of NAS tags. This value can be null if NAS does not return tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListStorageAccessPointsResponseBodyAccessPointsTags> Tags { get; set; }
            public class ListStorageAccessPointsResponseBodyAccessPointsTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>team</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ml</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of items per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A323836B-5BC6-45A6-8048-60675C23D67E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of access points that have mount permissions and match the keyword.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
