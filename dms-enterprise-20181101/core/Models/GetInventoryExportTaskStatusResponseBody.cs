// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetInventoryExportTaskStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The paginated results of table assets.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetInventoryExportTaskStatusResponseBodyData Data { get; set; }
        public class GetInventoryExportTaskStatusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The temporary download URL for the XLSX file. This parameter is returned when the status is SUCCESS and is an OSS pre-signed URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://cas-documents-service.oss-cn-shanghai.aliyuncs.com/Batch_Upload_Monitor_Domain.xlsx?Expires=1753150095&OSSAccessKeyId=LTAIuSosQIEgsbko&Signature=d3pTFzTD07pXU11x7%2FekBbWqQfk%3D">https://cas-documents-service.oss-cn-shanghai.aliyuncs.com/Batch_Upload_Monitor_Domain.xlsx?Expires=1753150095&amp;OSSAccessKeyId=LTAIuSosQIEgsbko&amp;Signature=d3pTFzTD07pXU11x7%2FekBbWqQfk%3D</a></para>
            /// </summary>
            [NameInMap("DownloadUrl")]
            [Validation(Required=false)]
            public string DownloadUrl { get; set; }

            /// <summary>
            /// <para>The reason for the failure. This parameter is returned when the status is FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NoPermission</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The expiration time of the download URL. The value is a UNIX timestamp in milliseconds. This parameter is returned when the status is SUCCESS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1761448390</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous export task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>edd26f83-a5b0-4b7a-950b-ec4cd1b75397</para>
            /// </summary>
            [NameInMap("ExportTaskId")]
            [Validation(Required=false)]
            public long? ExportTaskId { get; set; }

            /// <summary>
            /// <para>The recommended file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/crm-order-biz%3Bsrc%3Bmain%3Bresources%3Bmybatis%3Bmappers%3Brrscrm%3BOrderOutCountMapper.xml</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The status of the task. Valid values: INIT, RUNNING, SUCCESS, and FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The total number of exported records. This parameter is returned when the status is SUCCESS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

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
