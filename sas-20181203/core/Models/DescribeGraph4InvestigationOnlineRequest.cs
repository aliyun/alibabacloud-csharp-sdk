// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeGraph4InvestigationOnlineRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the alert event. You can call the <a href="~~DescribeSuspEvents~~">DescribeSuspEvents</a> operation to obtain the alert event ID. The value path is data.SuspEvents[index].UniqueInfo.</para>
        /// <para>This parameter is required. If this parameter is not specified, the API returns error code -101.</para>
        /// 
        /// <b>Example:</b>
        /// <para>786fc80896b25422b5324cb6e57bxxxx</para>
        /// </summary>
        [NameInMap("AnomalyId")]
        [Validation(Required=false)]
        public string AnomalyId { get; set; }

        /// <summary>
        /// <para>The UUID of the asset associated with the alert event. You can call the <a href="~~DescribeSuspEvents~~">DescribeSuspEvents</a> operation to obtain the asset UUID. The value path is data.SuspEvents[index].Uuid.</para>
        /// <para>This parameter is required. If this parameter is not specified, the API returns error code -101.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3502e4b0-f362-4059-84a2-f47fa2b5exxx</para>
        /// </summary>
        [NameInMap("AnomalyUuid")]
        [Validation(Required=false)]
        public string AnomalyUuid { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The namespace of the graph. Set the value to hundun_dc_online.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hundun_dc_online</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud accounts).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The ID of the vertex. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29872354f741b1b044b8a9b4e2ab****</para>
        /// </summary>
        [NameInMap("VertexId")]
        [Validation(Required=false)]
        public string VertexId { get; set; }

    }

}
