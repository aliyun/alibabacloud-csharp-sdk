// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of application protection instances.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<DescribeSasInstancesResponseBodyInstances> Instances { get; set; }
        public class DescribeSasInstancesResponseBodyInstances : TeaModel {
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
            /// <para>ATTACH</para>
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
            /// <para>67c7bf86301e0b331dda69fb</para>
            /// </summary>
            [NameInMap("ApplicationId")]
            [Validation(Required=false)]
            public string ApplicationId { get; set; }

            /// <summary>
            /// <para>The application name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Multi-template application verification</para>
            /// </summary>
            [NameInMap("ApplicationName")]
            [Validation(Required=false)]
            public string ApplicationName { get; set; }

            /// <summary>
            /// <para>Specifies whether protection circuit breaking is triggered. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Circuit breaking is triggered.</description></item>
            /// <item><description>false: Circuit breaking is not triggered.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CircuitSwitch")]
            [Validation(Required=false)]
            public bool? CircuitSwitch { get; set; }

            /// <summary>
            /// <para>The host ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100.120.160.154</para>
            /// </summary>
            [NameInMap("HostId")]
            [Validation(Required=false)]
            public string HostId { get; set; }

            /// <summary>
            /// <para>The hostname of the host where the instance resides.</para>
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
            /// <para>113.77.105.73</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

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
            [NameInMap("Language")]
            [Validation(Required=false)]
            public string Language { get; set; }

            /// <summary>
            /// <para>The version of the programming language used by the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.8</para>
            /// </summary>
            [NameInMap("LanguageVersion")]
            [Validation(Required=false)]
            public string LanguageVersion { get; set; }

            /// <summary>
            /// <para>The name of the operating system.</para>
            /// 
            /// <b>Example:</b>
            /// <para>linux</para>
            /// </summary>
            [NameInMap("OsName")]
            [Validation(Required=false)]
            public string OsName { get; set; }

            /// <summary>
            /// <para>The version of the operating system. This value is not returned currently.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7.9</para>
            /// </summary>
            [NameInMap("OsVersion")]
            [Validation(Required=false)]
            public string OsVersion { get; set; }

            /// <summary>
            /// <para>The process ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("Pid")]
            [Validation(Required=false)]
            public string Pid { get; set; }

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
            /// <para>java</para>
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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>43E763AE-E620-50FC-9859-055886036D1A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of instances that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
