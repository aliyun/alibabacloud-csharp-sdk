// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ClearCategoryMountedTablesResponseBody : TeaModel {
        /// <summary>
        /// <para>The clearing results.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ClearCategoryMountedTablesResponseBodyData Data { get; set; }
        public class ClearCategoryMountedTablesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the cleared category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FC-0F46B2A2E4FA22AF</para>
            /// </summary>
            [NameInMap("CategoryId")]
            [Validation(Required=false)]
            public long? CategoryId { get; set; }

            /// <summary>
            /// <para>The name of the cleared category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample category</para>
            /// </summary>
            [NameInMap("CategoryName")]
            [Validation(Required=false)]
            public string CategoryName { get; set; }

            /// <summary>
            /// <para>The number of mount relationships cleared. If DryRun is set to true, this value indicates the number of mount relationships that will be cleared.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ClearedRelationCount")]
            [Validation(Required=false)]
            public int? ClearedRelationCount { get; set; }

            /// <summary>
            /// <para>The number of affected tables after deduplication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ClearedTableCount")]
            [Validation(Required=false)]
            public int? ClearedTableCount { get; set; }

            /// <summary>
            /// <para>The sample IDs of the affected tables. A maximum of 200 IDs are returned.</para>
            /// </summary>
            [NameInMap("ClearedTableIds")]
            [Validation(Required=false)]
            public List<long?> ClearedTableIds { get; set; }

            /// <summary>
            /// <para>Indicates whether the dry run mode is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("DryRun")]
            [Validation(Required=false)]
            public bool? DryRun { get; set; }

            /// <summary>
            /// <para>The number of categories scanned in this operation, including the specified category and all its descendant categories.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ScannedCategoryCount")]
            [Validation(Required=false)]
            public int? ScannedCategoryCount { get; set; }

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
