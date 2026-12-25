// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeSiteMonitorExecutionPackageResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned for the packet capture query, which includes a list of download links for the packet capture files.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeSiteMonitorExecutionPackageResponseBodyData Data { get; set; }
        public class DescribeSiteMonitorExecutionPackageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of download links for the packet capture files.</para>
            /// </summary>
            [NameInMap("Urls")]
            [Validation(Required=false)]
            public List<DescribeSiteMonitorExecutionPackageResponseBodyDataUrls> Urls { get; set; }
            public class DescribeSiteMonitorExecutionPackageResponseBodyDataUrls : TeaModel {
                /// <summary>
                /// <para>The download link for the packet capture file.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://packet-download.docs.example.com/site-monitor/execution.pcap">https://packet-download.docs.example.com/site-monitor/execution.pcap</a></para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request, which is used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A701C2B3-945D-472A-93CB-5EF617D890AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API request was processed successfully. A value of true indicates success, and a value of false indicates failure. The download links for the packet capture files are returned in Data.Urls.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
