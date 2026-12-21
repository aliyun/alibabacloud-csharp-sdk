// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class SubmitCspmAiReportResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the API call. A value of 200 indicates success. If the call fails, an error code is returned, such as InvalidParam (invalid parameter) or InternalError (internal system error).</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The information about the report task. This parameter is returned after the task is submitted and includes the report ID, initial status, and generation mode.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public SubmitCspmAiReportResponseBodyData Data { get; set; }
        public class SubmitCspmAiReportResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The reserved field. The server in the current version does not return this field, and the value is always empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1779182000000</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The report generation pattern, which serves as an echo request for the Mode parameter. Currently, only HISTORY_DATA (generates a report based on historical check data) is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HISTORY_DATA</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The ID of the report, which is the unique identifier of the report task. The value is a 32-character hexadecimal string (a UUID without hyphens). You can use this ID to query the report by calling ListCspmAiReportHistory or export the report by calling ExportCspmAiReport.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e25d171bf21a487b819a96d607641e36</para>
            /// </summary>
            [NameInMap("ReportId")]
            [Validation(Required=false)]
            public string ReportId { get; set; }

            /// <summary>
            /// <para>The status of the report task (the value displayed externally). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>PROCESSING</b>: The task is being processed.</description></item>
            /// <item><description><b>SUCCESS</b>: The report is generated.</description></item>
            /// <item><description><b>FAILED</b>: The task failed, including timeouts.
            /// When the submission API returns a response, the task is just created, and this field is always PROCESSING. To query the final status, call ListCspmAiReportHistory.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PROCESSING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. Alibaba Cloud generates a unique identifier for each request to help you troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CB03A801-7A37-5686-8DC2-0B2A5E8B0011</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The call is successful.</description></item>
        /// <item><description>false: The call fails. If the call fails, the Code and Message parameters return the error code and error message.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
