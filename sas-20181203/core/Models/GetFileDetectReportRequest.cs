// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetFileDetectReportRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the event associated with the detected file. You must specify at least one of the EventId and FileHash parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>81****</para>
        /// </summary>
        [NameInMap("EventId")]
        [Validation(Required=false)]
        public long? EventId { get; set; }

        /// <summary>
        /// <para>The fields to query. You can specify multiple values separated by commas.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>ThreatTypes</b>: the type of the threat intelligence event.</para>
        /// </description></item>
        /// <item><description><para><b>Intelligences</b>: the threat intelligence event.</para>
        /// </description></item>
        /// <item><description><para><b>ThreatLevel</b>: the threat intelligence level.</para>
        /// </description></item>
        /// <item><description><para><b>Basic</b>: the basic information of the report, such as the scan result.</para>
        /// </description></item>
        /// <item><description><para><b>Sandbox</b>: the detailed detection report of the cloud sandbox.</para>
        /// </description></item>
        /// </list>
        /// <para>Note: The preceding values may not be accepted when SourceType is set to object_scan. Verify the available values by calling the operation without the Field parameter, or contact the product team to confirm the valid values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Basic,ThreatTypes,Intelligences,Sandbox</para>
        /// </summary>
        [NameInMap("Field")]
        [Validation(Required=false)]
        public string Field { get; set; }

        /// <summary>
        /// <para>The hash value of the file to be detected. You must specify at least one of the EventId and FileHash parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b63917332950e5d219d0737ffe31****</para>
        /// </summary>
        [NameInMap("FileHash")]
        [Validation(Required=false)]
        public string FileHash { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of the data source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>machine</b>: alerts for hosts.</description></item>
        /// <item><description><b>object_scan</b>: alerts for file detection.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>object_scan</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

    }

}
