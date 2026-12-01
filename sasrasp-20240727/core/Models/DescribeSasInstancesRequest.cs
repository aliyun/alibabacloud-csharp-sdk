// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The access method of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ATTACH: Automatic access.</description></item>
        /// <item><description>MANUAL: Manual access.</description></item>
        /// <item><description>ACK: ACK access.</description></item>
        /// <item><description>SAE: SAE access.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("AccessMethod")]
        [Validation(Required=false)]
        public string AccessMethod { get; set; }

        /// <summary>
        /// <para>The version of the RASP agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.1</para>
        /// </summary>
        [NameInMap("AgentVersion")]
        [Validation(Required=false)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// <para>The application ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>67e283ee866f097cf07d07bf</para>
        /// </summary>
        [NameInMap("ApplicationId")]
        [Validation(Required=false)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// <para>Specifies whether to query only instances that have triggered circuit breaking for protection. If you set this parameter to true, only instances with circuit breaking triggered are returned. If you set this parameter to false or do not specify this parameter, instances are not filtered by circuit breaking status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CircuitSwitch")]
        [Validation(Required=false)]
        public bool? CircuitSwitch { get; set; }

        /// <summary>
        /// <para>The list of host IDs.</para>
        /// </summary>
        [NameInMap("HostIdList")]
        [Validation(Required=false)]
        public List<string> HostIdList { get; set; }

        /// <summary>
        /// <para>The hostname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myhost</para>
        /// </summary>
        [NameInMap("HostName")]
        [Validation(Required=false)]
        public string HostName { get; set; }

        /// <summary>
        /// <para>The compatibility parameter. This parameter does not take effect. Use HostName instead.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myhost</para>
        /// </summary>
        [NameInMap("Hostname")]
        [Validation(Required=false)]
        public string Hostname { get; set; }

        /// <summary>
        /// <para>The IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.20.80.18</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>The page number to query. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Valid values: 1 to 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The programming language used by the application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>java: Java.</description></item>
        /// <item><description>nodejs: Node.js.</description></item>
        /// <item><description>php: PHP.</description></item>
        /// <item><description>python: Python.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>php</para>
        /// </summary>
        [NameInMap("RaspType")]
        [Validation(Required=false)]
        public string RaspType { get; set; }

        /// <summary>
        /// <para>The authorization status of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Authorized.</description></item>
        /// <item><description>1: Unauthorized.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SaleValidity")]
        [Validation(Required=false)]
        public int? SaleValidity { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>online: Online.</description></item>
        /// <item><description>offline: Offline.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>online</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
