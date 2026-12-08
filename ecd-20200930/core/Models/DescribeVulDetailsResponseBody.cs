// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class DescribeVulDetailsResponseBody : TeaModel {
        /// <summary>
        /// <para>The array of vulnerability details.</para>
        /// </summary>
        [NameInMap("Cves")]
        [Validation(Required=false)]
        public List<DescribeVulDetailsResponseBodyCves> Cves { get; set; }
        public class DescribeVulDetailsResponseBodyCves : TeaModel {
            /// <summary>
            /// <para>The CVE ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CVE-2017-6***</para>
            /// </summary>
            [NameInMap("CveId")]
            [Validation(Required=false)]
            public string CveId { get; set; }

            /// <summary>
            /// <para>The Common Vulnerability Scoring System (CVSS) score of the vulnerability, which evaluates the severity of the vulnerability. A higher score indicates a more severe vulnerability. Valid values: 0 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9.1</para>
            /// </summary>
            [NameInMap("CvssScore")]
            [Validation(Required=false)]
            public string CvssScore { get; set; }

            /// <summary>
            /// <para>The vulnerability summary.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This update makes quality improvements to the servicing stack, which is the component that installs Windows updates. Servicing stack updates (SSUs) ensure that you have a robust and reliable servicing stack so that your devices can receive and install Microsoft updates</para>
            /// </summary>
            [NameInMap("Summary")]
            [Validation(Required=false)]
            public string Summary { get; set; }

            /// <summary>
            /// <para>The vulnerability title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-05 Servicing Stack Update for Windows Server 2019 for x64-based Systems (KB5003243)</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
