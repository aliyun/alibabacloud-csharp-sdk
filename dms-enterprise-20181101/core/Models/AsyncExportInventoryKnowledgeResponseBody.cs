// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class AsyncExportInventoryKnowledgeResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the inventory task.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public AsyncExportInventoryKnowledgeResponseBodyData Data { get; set; }
        public class AsyncExportInventoryKnowledgeResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the asynchronous export task, which is used to poll the task status by calling GetInventoryExportTaskStatus.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4b3a9729-bf4f-4a5f-ad34-579f06e45cc9</para>
            /// </summary>
            [NameInMap("ExportTaskId")]
            [Validation(Required=false)]
            public long? ExportTaskId { get; set; }

            /// <summary>
            /// <para>The recommended file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>insert.sql</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The status of the task. The value is RUNNING when the task is successfully submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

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
