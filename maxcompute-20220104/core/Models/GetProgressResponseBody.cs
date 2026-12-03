// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetProgressResponseBody : TeaModel {
        /// <summary>
        /// <para>The paging query results.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetProgressResponseBodyData Data { get; set; }
        public class GetProgressResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of migration progress for each data source.</para>
            /// </summary>
            [NameInMap("objectList")]
            [Validation(Required=false)]
            public List<GetProgressResponseBodyDataObjectList> ObjectList { get; set; }
            public class GetProgressResponseBodyDataObjectList : TeaModel {
                /// <summary>
                /// <para>The number of migrated partitions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("partitionDone")]
                [Validation(Required=false)]
                public long? PartitionDone { get; set; }

                /// <summary>
                /// <para>The number of partitions pending migration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("partitionTodo")]
                [Validation(Required=false)]
                public long? PartitionTodo { get; set; }

                /// <summary>
                /// <para>The amount of migrated data, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1073741824</para>
                /// </summary>
                [NameInMap("sizeDone")]
                [Validation(Required=false)]
                public long? SizeDone { get; set; }

                /// <summary>
                /// <para>The amount of data pending migration, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>536870912</para>
                /// </summary>
                [NameInMap("sizeTodo")]
                [Validation(Required=false)]
                public long? SizeTodo { get; set; }

                /// <summary>
                /// <para>The ID of the data source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("sourceId")]
                [Validation(Required=false)]
                public long? SourceId { get; set; }

                /// <summary>
                /// <para>The name of the data source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>source_demo</para>
                /// </summary>
                [NameInMap("sourceName")]
                [Validation(Required=false)]
                public string SourceName { get; set; }

                /// <summary>
                /// <para>The number of running migration tasks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("taskDoing")]
                [Validation(Required=false)]
                public long? TaskDoing { get; set; }

                /// <summary>
                /// <para>The number of completed migration tasks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("taskDone")]
                [Validation(Required=false)]
                public long? TaskDone { get; set; }

                /// <summary>
                /// <para>The number of pending or failed migration tasks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("taskTodo")]
                [Validation(Required=false)]
                public long? TaskTodo { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNum")]
            [Validation(Required=false)]
            public int? PageNum { get; set; }

            /// <summary>
            /// <para>The number of data sources returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of data sources that meet the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
