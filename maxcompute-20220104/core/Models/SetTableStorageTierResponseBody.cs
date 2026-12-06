// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SetTableStorageTierResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tables or partitions for which the storage tier configuration failed. An empty list is returned if all operations succeed.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<SetTableStorageTierResponseBodyData> Data { get; set; }
        public class SetTableStorageTierResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The cause of the failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The specified partition does not exist.</para>
            /// </summary>
            [NameInMap("errorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The partition expression.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds=20261123/region=cn</para>
            /// </summary>
            [NameInMap("partitionSpec")]
            [Validation(Required=false)]
            public string PartitionSpec { get; set; }

            /// <summary>
            /// <para>The name of the schema.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("schemaName")]
            [Validation(Required=false)]
            public string SchemaName { get; set; }

            /// <summary>
            /// <para>The target storage tier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>lowfrequency</para>
            /// </summary>
            [NameInMap("storageTier")]
            [Validation(Required=false)]
            public string StorageTier { get; set; }

            /// <summary>
            /// <para>The name of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order_detail</para>
            /// </summary>
            [NameInMap("tableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
