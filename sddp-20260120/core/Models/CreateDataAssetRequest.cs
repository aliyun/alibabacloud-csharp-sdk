// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class CreateDataAssetRequest : TeaModel {
        /// <summary>
        /// <para>The list of data assets to be authorized. The list must contain at least one item. Each item must provide <c>InstanceId</c> and specify the asset type by using <c>ProductCode</c> or <c>ProductId</c>.</para>
        /// </summary>
        [NameInMap("DataAssetList")]
        [Validation(Required=false)]
        public List<CreateDataAssetRequestDataAssetList> DataAssetList { get; set; }
        public class CreateDataAssetRequestDataAssetList : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable data auditing. This parameter applies only to assets that support data auditing. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>Enable</c>: enables data auditing.</description></item>
            /// <item><description><c>Disable</c>: disables data auditing.</description></item>
            /// </list>
            /// <para>Omit this field if you do not need to configure this feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enable</para>
            /// </summary>
            [NameInMap("AuditStatus")]
            [Validation(Required=false)]
            public string AuditStatus { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable configuration risk detection. This parameter applies only to assets that support configuration risk detection. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>Enable</c>: enables configuration risk detection.</description></item>
            /// <item><description><c>Disable</c>: disables configuration risk detection.</description></item>
            /// </list>
            /// <para>Omit this field if you do not need to configure this feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enable</para>
            /// </summary>
            [NameInMap("ConfigRiskStatus")]
            [Validation(Required=false)]
            public string ConfigRiskStatus { get; set; }

            /// <summary>
            /// <para>The names of the databases involved in this authorization. Separate multiple names with commas (,). This parameter is required when you enable sensitive data detection for assets that require manual database specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales,inventory</para>
            /// </summary>
            [NameInMap("DbNames")]
            [Validation(Required=false)]
            public string DbNames { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable data detection and response (DDR). This parameter applies only to assets that support DDR. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>Enable</c>: enables data detection and response.</description></item>
            /// <item><description><c>Disable</c>: disables data detection and response.</description></item>
            /// </list>
            /// <para>Omit this field if you do not need to configure this feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enable</para>
            /// </summary>
            [NameInMap("DdrStatus")]
            [Validation(Required=false)]
            public string DdrStatus { get; set; }

            /// <summary>
            /// <para>The engine type of the destination database.</para>
            /// <list type="bullet">
            /// <item><description>For a self-managed database on ECS (<c>ProductCode=SelfDB</c> or <c>ProductId=6</c>), specify both <c>EngineType</c> and <c>Port</c> when you grant authorization for the database. For self-managed database detection, you can specify <c>MySQL</c>, <c>SQLServer</c>, <c>PostgreSQL</c>, or <c>Oracle</c> based on the actual engine.</description></item>
            /// <item><description>For an ApsaraDB instance, this parameter can be omitted if the engine type is included in the synchronized instance metadata. If you manually enable sensitive data detection and the engine type cannot be obtained from the asset metadata, specify the actual engine, such as <c>MongoDB</c>.</description></item>
            /// <item><description>For assets such as OSS that do not require database connections, this parameter is not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("EngineType")]
            [Validation(Required=false)]
            public string EngineType { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable sensitive data detection. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>Enable</c>: enables sensitive data detection.</description></item>
            /// <item><description><c>Disable</c>: disables sensitive data detection.</description></item>
            /// </list>
            /// <para>Omit this field if you do not need to configure this feature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enable</para>
            /// </summary>
            [NameInMap("IdentifyStatus")]
            [Validation(Required=false)]
            public string IdentifyStatus { get; set; }

            /// <summary>
            /// <para>Specifies whether to automatically enable sensitive data detection for databases that are subsequently added to the instance. This parameter applies only to database instances that support automatic authorization. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: automatically authorizes newly added databases.</description></item>
            /// <item><description><c>false</c>: disables automatic authorization for newly added databases.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("IncrementDbAutoAuth")]
            [Validation(Required=false)]
            public bool? IncrementDbAutoAuth { get; set; }

            /// <summary>
            /// <para>The identifier of the asset in the source product. This parameter is required. For example, specify the bucket name for OSS, the project name for MaxCompute, and the instance ID for RDS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-dsc-bucket</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>Specifies whether to initiate a scan immediately after sensitive data detection is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: initiates a scan immediately.</description></item>
            /// <item><description><c>false</c>: does not initiate an immediate scan for this authorization.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("InstantlyScan")]
            [Validation(Required=false)]
            public bool? InstantlyScan { get; set; }

            /// <summary>
            /// <para>The password of the database account used when you manually authorize sensitive data detection. This parameter is usually specified together with <c>UserName</c>. This parameter can be omitted if existing authorization credentials meet the reuse conditions. The example value is fictitious.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example-DbPassword-2026!</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The actual listening port of the destination database.</para>
            /// <list type="bullet">
            /// <item><description>For a self-managed database on ECS (<c>ProductCode=SelfDB</c> or <c>ProductId=6</c>), specify both <c>Port</c> and <c>EngineType</c> to locate the destination database under the instance when you grant authorization for the database. For example, if MySQL listens on port <c>3306</c>, specify <c>3306</c>.</description></item>
            /// <item><description>For an ApsaraDB instance, this parameter can be omitted if the port is included in the synchronized instance metadata. If you manually enable sensitive data detection and synchronization has not been performed for the specified database or the service cannot obtain the port, you must specify the actual port. For OceanBase, the connection port is obtained by tenant and can be omitted.</description></item>
            /// <item><description>For assets such as OSS that do not require database connections, this parameter is not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The code of the product to which the data asset belongs. This parameter is required if <c>ProductId</c> is not specified. Common valid values include <c>ODPS</c> (MaxCompute), <c>OSS</c>, <c>ADS</c> (AnalyticDB for MySQL), <c>OTS</c> (Tablestore), <c>RDS</c>, <c>SelfDB</c> (self-managed database on ECS), <c>DRDS</c> (PolarDB-X), <c>POLARDB</c>, <c>GPDB</c> (AnalyticDB for PostgreSQL), <c>OB</c> (OceanBase), <c>MongoDB</c>, <c>Redis</c>, <c>PolarDBX2</c> (PolarDB-X 2.0), <c>SLS</c>, <c>CPFS</c>, <c>Lindorm</c>, and <c>NAS</c>. The features that can be enabled depend on the asset type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The numeric ID of the product to which the data asset belongs. If both <c>ProductCode</c> and <c>ProductId</c> are specified, <c>ProductId</c> takes precedence. Common valid values and their mappings are as follows:</para>
            /// <list type="bullet">
            /// <item><description><c>1</c> (<c>ODPS</c>), <c>2</c> (<c>OSS</c>), <c>3</c> (<c>ADS</c>), <c>4</c> (<c>OTS</c>), <c>5</c> (<c>RDS</c>), and <c>6</c> (<c>SelfDB</c>).</description></item>
            /// <item><description><c>7</c> (<c>DRDS</c>), <c>8</c> (<c>POLARDB</c>), <c>9</c> (<c>GPDB</c>), <c>10</c> (<c>OB</c>), and <c>11</c> (<c>MongoDB</c>).</description></item>
            /// <item><description><c>25</c> (<c>Redis</c>), <c>27</c> (<c>PolarDBX2</c>), <c>28</c> (<c>SLS</c>), <c>29</c> (<c>CPFS</c>), <c>30</c> (<c>Lindorm</c>), and <c>32</c> (<c>NAS</c>).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public long? ProductId { get; set; }

            /// <summary>
            /// <para>The database account used when you manually authorize sensitive data detection. This parameter is usually specified together with <c>Password</c>. This parameter can be omitted for assets that support one-click authorization and use automatic connections.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dsc_reader</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The language code used in the request. Example for Simplified Chinese: <c>zh_cn</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
