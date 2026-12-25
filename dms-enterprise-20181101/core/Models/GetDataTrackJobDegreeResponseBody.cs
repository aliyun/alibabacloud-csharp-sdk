// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetDataTrackJobDegreeResponseBody : TeaModel {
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
        /// <para>The task progress details.</para>
        /// </summary>
        [NameInMap("JobDegree")]
        [Validation(Required=false)]
        public GetDataTrackJobDegreeResponseBodyJobDegree JobDegree { get; set; }
        public class GetDataTrackJobDegreeResponseBodyJobDegree : TeaModel {
            /// <summary>
            /// <para>The progress of downloading log files. The progress value ranges from 0 to 1. A value of 1 indicates that the log files have been downloaded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DownloadCompletionDegree")]
            [Validation(Required=false)]
            public double? DownloadCompletionDegree { get; set; }

            /// <summary>
            /// <para>The progress of parsing log files. The progress value ranges from 0 to 1. A value of 1 indicates that the log files have been parsed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("FilterCompletionDegree")]
            [Validation(Required=false)]
            public double? FilterCompletionDegree { get; set; }

            /// <summary>
            /// <para>The status of the data tracking task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: The task is being initialized.</description></item>
            /// <item><description><b>LISTING</b>: The task is retrieving the binary log list.</description></item>
            /// <item><description><b>LIST_SUCCESS</b>: The binary log list has been retrieved.</description></item>
            /// <item><description><b>DOWNLOADING</b>: The task is downloading binary logs.</description></item>
            /// <item><description><b>DOWNLOAD_FAIL</b>: The binary log download failed.</description></item>
            /// <item><description><b>DOWNLOAD_SUCCESS</b>: The binary log download is complete.</description></item>
            /// <item><description><b>FILTERING</b>: The task is parsing binary logs.</description></item>
            /// <item><description><b>FILTER_FAIL</b>: The binary log parsing failed.</description></item>
            /// <item><description><b>FILTER_SUCCESS</b>: The binary log parsing is complete.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FILTER_SUCCESS</para>
            /// </summary>
            [NameInMap("JobStatus")]
            [Validation(Required=false)]
            public string JobStatus { get; set; }

            /// <summary>
            /// <para>The progress of log retrieval. The progress value ranges from 0 to 1. A value of 1 indicates that log processing is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ListCompletionDegree")]
            [Validation(Required=false)]
            public double? ListCompletionDegree { get; set; }

            /// <summary>
            /// <para>The status description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>searching success</para>
            /// </summary>
            [NameInMap("StatusDesc")]
            [Validation(Required=false)]
            public string StatusDesc { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C51420E3-144A-4A94-B473-8662FCF4AD10</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request succeeded. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request succeeded.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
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
