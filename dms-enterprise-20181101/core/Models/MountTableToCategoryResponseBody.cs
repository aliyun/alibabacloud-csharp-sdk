// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class MountTableToCategoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The mount result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public MountTableToCategoryResponseBodyData Data { get; set; }
        public class MountTableToCategoryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the category to which the table is finally mounted. This parameter is empty if the table is only unmounted and no category parameters are specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FC-0F46B2A2E4FA22AF</para>
            /// </summary>
            [NameInMap("CategoryId")]
            [Validation(Required=false)]
            public long? CategoryId { get; set; }

            /// <summary>
            /// <para>Indicates whether a new mount relationship is created. A value of false indicates that the relationship between the table and the target category already exists.</para>
            /// </summary>
            [NameInMap("NewlyMounted")]
            [Validation(Required=false)]
            public bool? NewlyMounted { get; set; }

            /// <summary>
            /// <para>The IDs of the original categories from which the table is unmounted in this request. Under single-mount semantics, mounting the table to a new category automatically unmounts it from the old categories.</para>
            /// </summary>
            [NameInMap("RemovedCategoryIds")]
            [Validation(Required=false)]
            public List<long?> RemovedCategoryIds { get; set; }

            /// <summary>
            /// <para>The table ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1760934XXX</para>
            /// </summary>
            [NameInMap("TableId")]
            [Validation(Required=false)]
            public long? TableId { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.</description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
