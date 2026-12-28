// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListUnknownThreatDetectEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListUnknownThreatDetectEventResponseBodyData> Data { get; set; }
        public class ListUnknownThreatDetectEventResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The description of the analysis result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The detection result indicates a normal process</para>
            /// </summary>
            [NameInMap("AnalyzeDesc")]
            [Validation(Required=false)]
            public string AnalyzeDesc { get; set; }

            /// <summary>
            /// <para>The analysis result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>black</b>: Malicious process.</description></item>
            /// <item><description><b>white</b>: Normal process.</description></item>
            /// <item><description><b>abnormal</b>: Abnormal process.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>white</para>
            /// </summary>
            [NameInMap("AnalyzeResult")]
            [Validation(Required=false)]
            public string AnalyzeResult { get; set; }

            /// <summary>
            /// <para>The process chain.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;5133&quot;:&quot;pickup -l -t unix -u&quot;},{&quot;1077&quot;:&quot;/usr/libexec/postfix/master -w&quot;},{&quot;1&quot;:&quot;/usr/lib/systemd/systemd --switched-root --system --deserialize 22&quot;}]</para>
            /// </summary>
            [NameInMap("CmdChain")]
            [Validation(Required=false)]
            public string CmdChain { get; set; }

            /// <summary>
            /// <para>The command line of the process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sbin/sshd -D</para>
            /// </summary>
            [NameInMap("Cmdline")]
            [Validation(Required=false)]
            public string Cmdline { get; set; }

            /// <summary>
            /// <para>The number of occurrences.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The timestamp when the event first occurred.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1694576692000</para>
            /// </summary>
            [NameInMap("FirstTime")]
            [Validation(Required=false)]
            public long? FirstTime { get; set; }

            /// <summary>
            /// <para>The remarks for the handling action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Confirmed and handled</para>
            /// </summary>
            [NameInMap("HandleRemark")]
            [Validation(Required=false)]
            public string HandleRemark { get; set; }

            /// <summary>
            /// <para>The type of action taken to handle the alert event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AI</para>
            /// </summary>
            [NameInMap("HandleType")]
            [Validation(Required=false)]
            public string HandleType { get; set; }

            /// <summary>
            /// <para>The unique identifier of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30368144069e7567bbb10eabc2******</para>
            /// </summary>
            [NameInMap("HashKey")]
            [Validation(Required=false)]
            public string HashKey { get; set; }

            /// <summary>
            /// <para>The ID of the event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The name of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>centos****</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The public IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.XX.XX</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.42.XX.XX</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The timestamp when the event was last detected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1694576692000</para>
            /// </summary>
            [NameInMap("LastTime")]
            [Validation(Required=false)]
            public long? LastTime { get; set; }

            /// <summary>
            /// <para>The MD5 hash of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5b394b54ca632fe51c4ab4a6dbaf****</para>
            /// </summary>
            [NameInMap("Md5")]
            [Validation(Required=false)]
            public string Md5 { get; set; }

            /// <summary>
            /// <para>The command line of the parent process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sbin/sshd -D</para>
            /// </summary>
            [NameInMap("ParentCmdline")]
            [Validation(Required=false)]
            public string ParentCmdline { get; set; }

            /// <summary>
            /// <para>The ID of the parent process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("ParentPid")]
            [Validation(Required=false)]
            public string ParentPid { get; set; }

            /// <summary>
            /// <para>The path of the parent process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/bin/tar</para>
            /// </summary>
            [NameInMap("ParentProcessPath")]
            [Validation(Required=false)]
            public string ParentProcessPath { get; set; }

            /// <summary>
            /// <para>The ID of the process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("Pid")]
            [Validation(Required=false)]
            public string Pid { get; set; }

            /// <summary>
            /// <para>The path of the process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/bin/tar</para>
            /// </summary>
            [NameInMap("ProcessPath")]
            [Validation(Required=false)]
            public string ProcessPath { get; set; }

            /// <summary>
            /// <para>The SHA-256 hash of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3a6fed5fc11392b3ee9f81caf017b48640d7458766a8eb0382899a605b41****</para>
            /// </summary>
            [NameInMap("Sha256")]
            [Validation(Required=false)]
            public string Sha256 { get; set; }

            /// <summary>
            /// <para>The status of the event. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Unhandled.</description></item>
            /// <item><description><b>2</b>: Blocked.</description></item>
            /// <item><description><b>3</b>: Ignored.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The UUID of the asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6690a46c-0edb-4663-a641-3629d1a9****</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListUnknownThreatDetectEventResponseBodyPageInfo PageInfo { get; set; }
        public class ListUnknownThreatDetectEventResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of alerting events returned on the current page for paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page for paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries returned per page for paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>149</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7532B7EE-7CE7-5F4D-BF04-B12447******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
