// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeSasAssetStatisticsColumnResponseBody : TeaModel {
        /// <summary>
        /// <para>Zhu Meng</para>
        /// 
        /// <b>Example:</b>
        /// <para>FA04081D-25A1-486C-822A-61108E85B3BD</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Queries asset details based on the displayed columns on the Server(s) tab. The detailed information includes the server information, tag, VPC, operating system, and region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ServerInfo,tag,vpc,os,region</para>
        /// </summary>
        [NameInMap("StatisticsColumn")]
        [Validation(Required=false)]
        public string StatisticsColumn { get; set; }

    }

}
