// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeWebLockEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of <b>200</b> indicates success. Any other value indicates failure. You can use this field to identify the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The number of events returned on the current page. This operation does not populate this field, and it is always empty. The example is provided only for reference. For the total number of events, see TotalCount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The list of web tamper-proofing events.</para>
        /// </summary>
        [NameInMap("EventList")]
        [Validation(Required=false)]
        public List<DescribeWebLockEventsResponseBodyEventList> EventList { get; set; }
        public class DescribeWebLockEventsResponseBodyEventList : TeaModel {
            /// <summary>
            /// <para>The number of attempts. This operation does not populate this field, and it is always empty. The example is provided only for reference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public long? Count { get; set; }

            /// <summary>
            /// <para>The start time of the statistical window to which the event belongs. The event occurrence time is rounded down to the nearest 10 minutes. The value is a UNIX timestamp in milliseconds. This operation does not populate this field, and it is always empty. The example is provided only for reference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1657178400000</para>
            /// </summary>
            [NameInMap("Ds")]
            [Validation(Required=false)]
            public long? Ds { get; set; }

            /// <summary>
            /// <para>The name of the web tamper-proofing event. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>add</b>: Abnormal file addition.</description></item>
            /// <item><description><b>modify</b>: Abnormal file modification.</description></item>
            /// <item><description><b>delete</b>: Abnormal file deletion.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>modify</para>
            /// </summary>
            [NameInMap("EventName")]
            [Validation(Required=false)]
            public string EventName { get; set; }

            /// <summary>
            /// <para>The protection mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>audit</b>: Alert mode.</description></item>
            /// <item><description><b>web_lock</b>: Block Mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>audit</para>
            /// </summary>
            [NameInMap("EventType")]
            [Validation(Required=false)]
            public string EventType { get; set; }

            /// <summary>
            /// <para>The latest time when the event occurred. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1657178400000</para>
            /// </summary>
            [NameInMap("GmtEvent")]
            [Validation(Required=false)]
            public long? GmtEvent { get; set; }

            /// <summary>
            /// <para>The ID of the event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3555953980</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The name of the asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sql-test-001</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The public IP address of the affected asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8.210.XX.XX</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.25.XX.XX</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The vulnerability priority. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>medium</b>: Medium-risk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>medium</para>
            /// </summary>
            [NameInMap("Level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The operating system of the asset instance. This operation does not populate this field, and it is always empty. The example is provided only for reference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Linux</para>
            /// </summary>
            [NameInMap("Os")]
            [Validation(Required=false)]
            public string Os { get; set; }

            /// <summary>
            /// <para>The absolute path of the tampered file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/home/admin/tomcat/aaa.log</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The name of the process. This operation does not populate this field, and it is always empty. The example is provided only for reference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cron</para>
            /// </summary>
            [NameInMap("ProcessName")]
            [Validation(Required=false)]
            public string ProcessName { get; set; }

            /// <summary>
            /// <para>The path of the process. This operation does not populate this field, and it is always empty. The example is provided only for reference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sbin/cron</para>
            /// </summary>
            [NameInMap("ProcessPath")]
            [Validation(Required=false)]
            public string ProcessPath { get; set; }

            /// <summary>
            /// <para>The whitelist status of the process. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Added to whitelist.</description></item>
            /// <item><description><b>0</b>: Not added to whitelist.
            /// This operation does not populate this field, and it is always empty. The example is provided only for reference.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ProcessStatus")]
            [Validation(Required=false)]
            public int? ProcessStatus { get; set; }

            /// <summary>
            /// <para>The error code returned by the client when protection fails. If protection succeeds, an empty string is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Solution")]
            [Validation(Required=false)]
            public string Solution { get; set; }

            /// <summary>
            /// <para>The status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Not handled.</description></item>
            /// <item><description><b>2</b>: Ignored.</description></item>
            /// <item><description><b>4</b>: Offline.</description></item>
            /// <item><description><b>8</b>: False positive.</description></item>
            /// <item><description><b>10</b>: Added to whitelist.</description></item>
            /// <item><description><b>16</b>: Handling.</description></item>
            /// <item><description><b>32</b>: Defended.</description></item>
            /// <item><description><b>64</b>: Invalidated.</description></item>
            /// <item><description><b>128</b>: Deleted.</description></item>
            /// <item><description><b>512</b>: Automatically handled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The UUID of the asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>49e25e0f-bb51-4a5a-a1b3-13a4ddaa****</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>The detailed information about the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The current page number returned during a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The maximum number of entries returned per page during a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is generated by Alibaba Cloud and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call was successful.</description></item>
        /// <item><description><b>false</b>: The call failed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of web tamper-proofing events.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
