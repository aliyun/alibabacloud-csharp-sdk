// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class QueryConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The data overview.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryConfigResponseBodyData Data { get; set; }
        public class QueryConfigResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ZooKeeper SASL forced authentication switch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AuthEnabled")]
            [Validation(Required=false)]
            public bool? AuthEnabled { get; set; }

            /// <summary>
            /// <para>The reserved field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("AutopurgePurgeInterval")]
            [Validation(Required=false)]
            public string AutopurgePurgeInterval { get; set; }

            /// <summary>
            /// <para>The reserved field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("AutopurgeSnapRetainCount")]
            [Validation(Required=false)]
            public string AutopurgeSnapRetainCount { get; set; }

            /// <summary>
            /// <para>The cluster name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name</para>
            /// </summary>
            [NameInMap("ClusterName")]
            [Validation(Required=false)]
            public string ClusterName { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether RAM authentication is enabled for the configuration center. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConfigAuthEnabled")]
            [Validation(Required=false)]
            public bool? ConfigAuthEnabled { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether the configuration center of the current cluster supports Resource Access Management (RAM) authentication. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConfigAuthSupported")]
            [Validation(Required=false)]
            public bool? ConfigAuthSupported { get; set; }

            /// <summary>
            /// <para>The maximum content size for a single configuration, in KB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("ConfigContentLimit")]
            [Validation(Required=false)]
            public long? ConfigContentLimit { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether configuration encryption is enabled in the configuration center of the current cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConfigSecretEnabled")]
            [Validation(Required=false)]
            public bool? ConfigSecretEnabled { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether the current cluster supports configuration encryption in the configuration center. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConfigSecretSupported")]
            [Validation(Required=false)]
            public bool? ConfigSecretSupported { get; set; }

            /// <summary>
            /// <para>Specifies whether the Nacos open source console is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ConsoleUIEnabled")]
            [Validation(Required=false)]
            public bool? ConsoleUIEnabled { get; set; }

            /// <summary>
            /// <para>Specifies whether four-letter-word commands are enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enable4lw")]
            [Validation(Required=false)]
            public bool? Enable4lw { get; set; }

            /// <summary>
            /// <para>Specifies whether to open port 8761 for Eureka protocol access. If this port is closed, applications cannot use the Eureka protocol for service registration and discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EurekaSupported")]
            [Validation(Required=false)]
            public bool? EurekaSupported { get; set; }

            /// <summary>
            /// <para>The ZooKeeper parameter. Specifies whether TTL configuration is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ExtendedTypesEnable")]
            [Validation(Required=false)]
            public bool? ExtendedTypesEnable { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The maximum connection time for the instance, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("InitLimit")]
            [Validation(Required=false)]
            public string InitLimit { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The maximum amount of data for each node, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("JuteMaxbuffer")]
            [Validation(Required=false)]
            public string JuteMaxbuffer { get; set; }

            /// <summary>
            /// <para>The reserved field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("JvmFlagsCustom")]
            [Validation(Required=false)]
            public string JvmFlagsCustom { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether MCP is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("MCPEnabled")]
            [Validation(Required=false)]
            public bool? MCPEnabled { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether MCP is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("MCPSupported")]
            [Validation(Required=false)]
            public bool? MCPSupported { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The maximum number of connections between a single client and a single server. If this parameter is set to 0, no limit is imposed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("MaxClientCnxns")]
            [Validation(Required=false)]
            public string MaxClientCnxns { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The maximum timeout period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("MaxSessionTimeout")]
            [Validation(Required=false)]
            public string MaxSessionTimeout { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The minimum timeout period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("MinSessionTimeout")]
            [Validation(Required=false)]
            public string MinSessionTimeout { get; set; }

            /// <summary>
            /// <para>The Nacos runtime configuration.</para>
            /// </summary>
            [NameInMap("NacosRunningEnv")]
            [Validation(Required=false)]
            public QueryConfigResponseBodyDataNacosRunningEnv NacosRunningEnv { get; set; }
            public class QueryConfigResponseBodyDataNacosRunningEnv : TeaModel {
                /// <summary>
                /// <para>Specifies whether empty push protection is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("emptyProtect")]
                [Validation(Required=false)]
                public bool? EmptyProtect { get; set; }

                /// <summary>
                /// <para>Specifies whether Nacos security protection is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("fenceEnabled")]
                [Validation(Required=false)]
                public bool? FenceEnabled { get; set; }

                /// <summary>
                /// <para>The Nacos security protection policy.</para>
                /// </summary>
                [NameInMap("fencePolicy")]
                [Validation(Required=false)]
                public QueryConfigResponseBodyDataNacosRunningEnvFencePolicy FencePolicy { get; set; }
                public class QueryConfigResponseBodyDataNacosRunningEnvFencePolicy : TeaModel {
                    /// <summary>
                    /// <para>The list of modules for which security protection is enabled.</para>
                    /// </summary>
                    [NameInMap("enabledModules")]
                    [Validation(Required=false)]
                    public List<string> EnabledModules { get; set; }

                    /// <summary>
                    /// <para>The interception policy mapping for security protection.</para>
                    /// </summary>
                    [NameInMap("interceptPolicy")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> InterceptPolicy { get; set; }

                    /// <summary>
                    /// <para>The service name for security protection.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>query_security_check</para>
                    /// </summary>
                    [NameInMap("serviceName")]
                    [Validation(Required=false)]
                    public string ServiceName { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether Nacos canary authentication is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("grayAuth")]
                [Validation(Required=false)]
                public string GrayAuth { get; set; }

            }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether RAM authentication is enabled for the registry center. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("NamingAuthEnabled")]
            [Validation(Required=false)]
            public bool? NamingAuthEnabled { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether the current cluster supports RAM authentication for services. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NamingAuthSupported")]
            [Validation(Required=false)]
            public bool? NamingAuthSupported { get; set; }

            /// <summary>
            /// <para>The Nacos configuration. Specifies whether the current cluster supports service creation. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NamingCreateServiceSupported")]
            [Validation(Required=false)]
            public bool? NamingCreateServiceSupported { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. Specifies whether super permissions are enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("OpenSuperAcl")]
            [Validation(Required=false)]
            public bool? OpenSuperAcl { get; set; }

            /// <summary>
            /// <para>The user password. This value is displayed when OpenSuperAcl is set to true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>password</para>
            /// </summary>
            [NameInMap("PassWord")]
            [Validation(Required=false)]
            public string PassWord { get; set; }

            /// <summary>
            /// <para>Specifies whether the Prometheus service discovery protocol is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PrometheusSdProtocolEnabled")]
            [Validation(Required=false)]
            public string PrometheusSdProtocolEnabled { get; set; }

            /// <summary>
            /// <para>Specifies whether the current cluster has been restarted and the new configuration is applied. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The restart succeeded.</description></item>
            /// <item><description>false: The restart failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("RestartFlag")]
            [Validation(Required=false)]
            public bool? RestartFlag { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The frequency of generating snapshots.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100000</para>
            /// </summary>
            [NameInMap("SnapshotCount")]
            [Validation(Required=false)]
            public string SnapshotCount { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. The connection timeout period for the instance, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("SyncLimit")]
            [Validation(Required=false)]
            public string SyncLimit { get; set; }

            /// <summary>
            /// <para>MSE Nacos supports TLS encryption in transit starting from version 2.1.2.1. You must upgrade nacos-client to version 2.2.1 or later. After TLS is enabled, performance decreases by about 10%. Evaluate the system capacity properly. For operation guidelines, refer to Nacos TLS encryption in transit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("TLSEnabled")]
            [Validation(Required=false)]
            public bool? TLSEnabled { get; set; }

            /// <summary>
            /// <para>The ZooKeeper configuration. A time unit in the engine. The default value is 2000 milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("TickTime")]
            [Validation(Required=false)]
            public string TickTime { get; set; }

            /// <summary>
            /// <para>The username. This value is displayed when OpenSuperAcl is set to true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Request processed successfully</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8BD1E58D-0755-42AC-A599-E6B55112EC53</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The request result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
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
