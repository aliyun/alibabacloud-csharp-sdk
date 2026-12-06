// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListTablePartitionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The table partitions and pagination information for the current page.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListTablePartitionsResponseBodyData Data { get; set; }
        public class ListTablePartitionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pagination cursor for the next page. An empty value indicates that there are no more pages for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_next_marker</para>
            /// </summary>
            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            /// <summary>
            /// <para>The number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

            /// <summary>
            /// <para>The list of partitions on the current page.</para>
            /// </summary>
            [NameInMap("partitions")]
            [Validation(Required=false)]
            public List<ListTablePartitionsResponseBodyDataPartitions> Partitions { get; set; }
            public class ListTablePartitionsResponseBodyDataPartitions : TeaModel {
                /// <summary>
                /// <para>The creation time of the partition. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("creationTime")]
                [Validation(Required=false)]
                public long? CreationTime { get; set; }

                /// <summary>
                /// <para>The last access time of the partition data. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("lastAccessTime")]
                [Validation(Required=false)]
                public long? LastAccessTime { get; set; }

                /// <summary>
                /// <para>The last modification time of the partition metadata. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("lastDDLTime")]
                [Validation(Required=false)]
                public long? LastDDLTime { get; set; }

                /// <summary>
                /// <para>The last modification time of the partition data. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("lastModifiedTime")]
                [Validation(Required=false)]
                public long? LastModifiedTime { get; set; }

                /// <summary>
                /// <para>The partition specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds=20261101</para>
                /// </summary>
                [NameInMap("partitionSpec")]
                [Validation(Required=false)]
                public string PartitionSpec { get; set; }

                /// <summary>
                /// <para>The physical storage size of the partition, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("physicalSize")]
                [Validation(Required=false)]
                public long? PhysicalSize { get; set; }

                /// <summary>
                /// <para>The logical data size of the partition, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("size")]
                [Validation(Required=false)]
                public long? Size { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. You can use this ID to query request logs and troubleshoot exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
