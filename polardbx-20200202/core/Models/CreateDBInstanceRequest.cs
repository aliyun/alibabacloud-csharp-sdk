// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class CreateDBInstanceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable auto-renewal. Default value: true. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Enables auto-renewal.</description></item>
        /// <item><description><b>false</b>: Disables auto-renewal.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoRenew")]
        [Validation(Required=false)]
        public bool? AutoRenew { get; set; }

        /// <summary>
        /// <para>The number of compute nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CNNodeCount")]
        [Validation(Required=false)]
        public int? CNNodeCount { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can specify a unique value for each request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxxxxx-xxx</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The compute node class. This parameter is required when you create an Enterprise Edition instance and is not required for a Standard Edition instance.</para>
        /// <para>Enterprise Edition local node specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>polarx.x4.medium.2e</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.large.2e</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.xlarge.2e</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.2xlarge.2e</b>: 16 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x8.large.2e</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x2.large.2x</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x4.xlarge.2x</b>: 8 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.xlarge.2e</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.2xlarge.2e</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x4.4xlarge.2e</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.4xlarge.2e</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>polarx.st.8xlarge.2e</b>: 60 vCPUs, 470 GB (dedicated)</description></item>
        /// <item><description><b>polarx.st.12xlarge.2e</b>: 90 vCPUs, 720 GB (dedicated)</description></item>
        /// </list>
        /// <para>Enterprise Edition cloud node specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>polarx.x4.medium.c2e</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.large.c2e</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.xlarge.c2e</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x4.2xlarge.c2e</b>: 16 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.x8.large.c2e</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x2.large.c2x</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x4.xlarge.c2x</b>: 8 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.xlarge.c2e</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.2xlarge.c2e</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x4.4xlarge.c2e</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.x8.4xlarge.c2e</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>polarx.st.8xlarge.c2e</b>: 60 vCPUs, 470 GB (dedicated)</description></item>
        /// <item><description><b>polarx.st.12xlarge.c2e</b>: 90 vCPUs, 720 GB (dedicated)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>polarx.x4.medium.2e</para>
        /// </summary>
        [NameInMap("CnClass")]
        [Validation(Required=false)]
        public string CnClass { get; set; }

        /// <summary>
        /// <para>The CPU architecture type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>x86</para>
        /// </summary>
        [NameInMap("CpuType")]
        [Validation(Required=false)]
        public string CpuType { get; set; }

        /// <summary>
        /// <para>The node class for the Standard Edition. This parameter is required when you create a Standard Edition instance and is not required for an Enterprise Edition instance.</para>
        /// <para>Standard Edition local disk specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>mysql.n8.small.25</b>: 1 vCPU, 8 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n2.medium.25</b>: 2 vCPUs, 4 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.medium.25</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n8.medium.25</b>: 2 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n2.large.25</b>: 4 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.large.25</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n8.large.25</b>: 4 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n2.xlarge.25</b>: 8 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.xlarge.25</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n8.xlarge.25</b>: 8 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n2.2xlarge.25</b>: 16 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.2xlarge.25</b>: 16 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n8.2xlarge.25</b>: 16 vCPUs, 128 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.x2.medium.25</b>: 2 vCPUs, 4 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.medium.25</b>: 2 vCPUs, 8 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.medium.25</b>: 2 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x2.large.25</b>: 4 vCPUs, 8 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.large.25</b>: 4 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.large.25</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x2.xlarge.25</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.xlarge.25</b>: 8 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.xlarge.25</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x2.2xlarge.25</b>: 16 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.2xlarge.25</b>: 16 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.2xlarge.25</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.4xlarge.25</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.4xlarge.25</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.8xlarge.25</b>: 64 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.8xlarge.25</b>: 64 vCPUs, 512 GB (dedicated)</description></item>
        /// <item><description><b>mysql.st.12xlarge.25</b>: 90 vCPUs, 720 GB (dedicated)</description></item>
        /// </list>
        /// <para>Standard Edition cloud disk specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>polarx.mysql.n2.medium.c25</b>: 2 vCPUs, 4 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.medium.c25</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n8.medium.c25</b>: 2 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n2.large.c25</b>: 4 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.large.c25</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n8.large.c25</b>: 4 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n2.xlarge.c25</b>: 8 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.xlarge.c25</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n8.xlarge.c25</b>: 8 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.x2.medium.c25</b>: 2 vCPUs, 4 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.medium.c25</b>: 2 vCPUs, 8 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.medium.c25</b>: 2 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.large.c25</b>: 4 vCPUs, 8 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.large.c25</b>: 4 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.large.c25</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.xlarge.c25</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.xlarge.c25</b>: 8 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.xlarge.c25</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.2xlarge.c25</b>: 16 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.2xlarge.c25</b>: 16 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.2xlarge.c25</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.4xlarge.c25</b>: 32 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.4xlarge.c25</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.4xlarge.c25</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.8xlarge.c25</b>: 64 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.8xlarge.c25</b>: 64 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.8xlarge.c25</b>: 64 vCPUs, 512 GB (dedicated)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>polarx.x4.2xlarge.2d</para>
        /// </summary>
        [NameInMap("DBNodeClass")]
        [Validation(Required=false)]
        public string DBNodeClass { get; set; }

        /// <summary>
        /// <para>The number of nodes in the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Standard Edition: 1.</description></item>
        /// <item><description>Enterprise Edition: A value greater than or equal to 2.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("DBNodeCount")]
        [Validation(Required=false)]
        public int? DBNodeCount { get; set; }

        /// <summary>
        /// <para>The number of storage nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DNNodeCount")]
        [Validation(Required=false)]
        public int? DNNodeCount { get; set; }

        /// <summary>
        /// <para>The description of the database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ods_api_apidata_mobilegame_pay_api_di</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The storage node class. This parameter is required when you create an Enterprise Edition instance and is not required for a Standard Edition instance.</para>
        /// <para>Enterprise Edition local node specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>mysql.n2.medium.25</b>: 2 vCPUs, 4 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.medium.25</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n2.large.25</b>: 4 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.large.25</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.xlarge.25</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.n4.2xlarge.25</b>: 16 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>mysql.x4.large.25</b>: 4 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.large.25</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x2.xlarge.25</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.xlarge.25</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.2xlarge.25</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x4.4xlarge.25</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.4xlarge.25</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>mysql.st.8xlarge.25</b>: 60 vCPUs, 470 GB (dedicated)</description></item>
        /// <item><description><b>mysql.st.12xlarge.25</b>: 90 vCPUs, 720 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.45xlarge.25</b>: 180 vCPUs, 1440 GB (dedicated)</description></item>
        /// <item><description><b>mysql.x8.60xlarge.25</b>: 240 vCPUs, 1920 GB (dedicated)</description></item>
        /// </list>
        /// <para>Enterprise Edition cloud node specifications:</para>
        /// <list type="bullet">
        /// <item><description><b>polarx.mysql.n2.medium.c25</b>: 2 vCPUs, 4 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.medium.c25</b>: 2 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n2.large.c25</b>: 4 vCPUs, 8 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.large.c25</b>: 4 vCPUs, 16 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.xlarge.c25</b>: 8 vCPUs, 32 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.n4.2xlarge.c25</b>: 16 vCPUs, 64 GB (general-purpose)</description></item>
        /// <item><description><b>polarx.mysql.x4.large.c25</b>: 4 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.large.c25</b>: 4 vCPUs, 32 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x2.xlarge.c25</b>: 8 vCPUs, 16 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.xlarge.c25</b>: 8 vCPUs, 64 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.2xlarge.c25</b>: 16 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x4.4xlarge.c25</b>: 32 vCPUs, 128 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.4xlarge.c25</b>: 32 vCPUs, 256 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.st.8xlarge.c25</b>: 60 vCPUs, 470 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.st.12xlarge.c25</b>: 90 vCPUs, 720 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.45xlarge.c25</b>: 180 vCPUs, 1440 GB (dedicated)</description></item>
        /// <item><description><b>polarx.mysql.x8.60xlarge.c25</b>: 240 vCPUs, 1920 GB (dedicated)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>mysql.n4.medium.25</para>
        /// </summary>
        [NameInMap("DnClass")]
        [Validation(Required=false)]
        public string DnClass { get; set; }

        /// <summary>
        /// <para>The disk space size of the storage node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1500</para>
        /// </summary>
        [NameInMap("DnStorageSpace")]
        [Validation(Required=false)]
        public string DnStorageSpace { get; set; }

        /// <summary>
        /// <para>The MySQL DPI engine version. Valid values: 5.7 and 8.0.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5.7</para>
        /// </summary>
        [NameInMap("EngineVersion")]
        [Validation(Required=false)]
        public string EngineVersion { get; set; }

        /// <summary>
        /// <para>The extra parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("ExtraParams")]
        [Validation(Required=false)]
        public Dictionary<string, string> ExtraParams { get; set; }

        /// <summary>
        /// <para>Specifies whether the created instance is a column store read-only instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsColumnarReadDBInstance")]
        [Validation(Required=false)]
        public bool? IsColumnarReadDBInstance { get; set; }

        /// <summary>
        /// <para>Specifies whether the instance is a read-only instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The instance is a read-only instance.</description></item>
        /// <item><description><b>false</b>: The instance is not a read-only instance.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsReadDBInstance")]
        [Validation(Required=false)]
        public bool? IsReadDBInstance { get; set; }

        /// <summary>
        /// <para>The network type. Only VPC is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc</para>
        /// </summary>
        [NameInMap("NetworkType")]
        [Validation(Required=false)]
        public string NetworkType { get; set; }

        /// <summary>
        /// <para>The minor version number. This parameter is generally not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>polardb-2.4.0_standard_xcluster8.4.20-20260331</para>
        /// </summary>
        [NameInMap("OriginMinorVersion")]
        [Validation(Required=false)]
        public string OriginMinorVersion { get; set; }

        /// <summary>
        /// <para>The billing method of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PREPAY</b>: Subscription.</description></item>
        /// <item><description><b>POSTPAY</b>: Pay-as-you-go.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PREPAY</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The billing cycle. For subscription instances, valid values are Year and Month. For pay-as-you-go instances, the default value is Hour.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Month</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        /// <summary>
        /// <para>The name of the primary instance. This parameter is required if the instance is a read-only instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pxc-*********</para>
        /// </summary>
        [NameInMap("PrimaryDBInstanceName")]
        [Validation(Required=false)]
        public string PrimaryDBInstanceName { get; set; }

        /// <summary>
        /// <para>The primary zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen-e</para>
        /// </summary>
        [NameInMap("PrimaryZone")]
        [Validation(Required=false)]
        public string PrimaryZone { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group ID. This parameter can be left empty and is currently not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The secondary zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen-a</para>
        /// </summary>
        [NameInMap("SecondaryZone")]
        [Validation(Required=false)]
        public string SecondaryZone { get; set; }

        /// <summary>
        /// <para>The edition of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>enterprise: Enterprise Edition.</description></item>
        /// <item><description>standard: Standard Edition.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("Series")]
        [Validation(Required=false)]
        public string Series { get; set; }

        /// <summary>
        /// <para>The Serverless configuration. This parameter is required when PayType is set to Serverless. Only the Standard Edition with agile DN Serverless is supported. The CN PCU field is not supported. The classCode uses 1 PCU as the resource unit. DnBaselinePcu is configured independently, and the initial resources are calculated by multiplying the unit resources by DnBaselinePcu. The valid range for users is 0.5 to 32 PCUs. The scale-to-zero feature is not available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ServerlessMode&quot;:&quot;SENSITIVE&quot;,&quot;DnBaselinePcu&quot;:2,&quot;DnMaxPcu&quot;:4,&quot;RuleTemplateVersion&quot;:&quot;standard-sensitive-v1&quot;,&quot;Rules&quot;:[{&quot;category&quot;:&quot;enlarge&quot;,&quot;rule_num&quot;:1,&quot;window&quot;:3,&quot;silence_period&quot;:10,&quot;metric_expressions&quot;:[{&quot;metric&quot;:&quot;cpu_usage&quot;,&quot;operator&quot;:&quot;&gt;&quot;,&quot;threshold&quot;:80}]}]}</para>
        /// </summary>
        [NameInMap("ServerlessConfiguration")]
        [Validation(Required=false)]
        public CreateDBInstanceRequestServerlessConfiguration ServerlessConfiguration { get; set; }
        public class CreateDBInstanceRequestServerlessConfiguration : TeaModel {
            /// <summary>
            /// <para>The baseline PCU for the data node (DN). Valid values: 0.5 to 32, in increments of 0.5. The value is strictly verified by the backend. The agile mode only supports DN elastic scaling, and scale-to-zero is not available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("DnBaselinePcu")]
            [Validation(Required=false)]
            public double? DnBaselinePcu { get; set; }

            /// <summary>
            /// <para>The maximum PCU for the DN. Valid values: 0.5 to 32, in increments of 0.5. The value must be greater than DnBaselinePcu and is strictly verified by the backend.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("DnMaxPcu")]
            [Validation(Required=false)]
            public double? DnMaxPcu { get; set; }

            /// <summary>
            /// <para>The version of the elastic scaling rule template. This parameter must be provided together with a non-empty Rules list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>standard-sensitive-v1</para>
            /// </summary>
            [NameInMap("RuleTemplateVersion")]
            [Validation(Required=false)]
            public string RuleTemplateVersion { get; set; }

            /// <summary>
            /// <para>The list of elastic scaling rules. You must specify at least one valid rule.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<CreateDBInstanceRequestServerlessConfigurationRules> Rules { get; set; }
            public class CreateDBInstanceRequestServerlessConfigurationRules : TeaModel {
                /// <summary>
                /// <para>The category of the elastic scaling rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>enlarge: scale-out.</description></item>
                /// <item><description>shrink: scale-in.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>enlarge</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>The list of metric expressions that trigger the rule.</para>
                /// </summary>
                [NameInMap("MetricExpressions")]
                [Validation(Required=false)]
                public List<CreateDBInstanceRequestServerlessConfigurationRulesMetricExpressions> MetricExpressions { get; set; }
                public class CreateDBInstanceRequestServerlessConfigurationRulesMetricExpressions : TeaModel {
                    /// <summary>
                    /// <para>The name of the metric, such as cpu_usage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cpu_usage</para>
                    /// </summary>
                    [NameInMap("Metric")]
                    [Validation(Required=false)]
                    public string Metric { get; set; }

                    /// <summary>
                    /// <para>The comparison operator for the metric.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <remarks>
                    /// </remarks>
                    /// </summary>
                    [NameInMap("Operator")]
                    [Validation(Required=false)]
                    public string Operator { get; set; }

                    /// <summary>
                    /// <para>The threshold that triggers the metric. The CPU utilization is expressed as a percentage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80</para>
                    /// </summary>
                    [NameInMap("Threshold")]
                    [Validation(Required=false)]
                    public double? Threshold { get; set; }

                }

                /// <summary>
                /// <para>The rule number, which must be a positive integer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RuleNum")]
                [Validation(Required=false)]
                public int? RuleNum { get; set; }

                /// <summary>
                /// <para>The silence period after the rule is triggered, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("SilencePeriod")]
                [Validation(Required=false)]
                public int? SilencePeriod { get; set; }

                /// <summary>
                /// <para>The size of the calculation window for the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Window")]
                [Validation(Required=false)]
                public int? Window { get; set; }

            }

            /// <summary>
            /// <para>The Serverless mode. Currently, only SENSITIVE for the Standard Edition agile mode is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SENSITIVE</para>
            /// </summary>
            [NameInMap("ServerlessMode")]
            [Validation(Required=false)]
            public string ServerlessMode { get; set; }

        }

        /// <summary>
        /// <para>The specification category. Valid values: general, exclusive, col_general, and col_exclusive. This parameter is required when SpecificationComplete is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>general</para>
        /// </summary>
        [NameInMap("SpecCategory")]
        [Validation(Required=false)]
        public string SpecCategory { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the complete specification selection mode. If this parameter is set to true, the backend uses the SpecCategory and all specification parameters provided by the caller, and no longer performs server-side specification inference.</para>
        /// </summary>
        [NameInMap("SpecificationComplete")]
        [Validation(Required=false)]
        public bool? SpecificationComplete { get; set; }

        /// <summary>
        /// <para>The storage type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>custom_local_ssd: Local disk.</description></item>
        /// <item><description>cloud_auto: Cloud disk.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_auto</para>
        /// </summary>
        [NameInMap("StorageType")]
        [Validation(Required=false)]
        public string StorageType { get; set; }

        /// <summary>
        /// <para>The tertiary active zone in a Three-zone deployment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen-e</para>
        /// </summary>
        [NameInMap("TertiaryZone")]
        [Validation(Required=false)]
        public string TertiaryZone { get; set; }

        /// <summary>
        /// <para>The topology type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>3azones</b>: Three-zone deployment (three active zones).</description></item>
        /// <item><description><b>1azone</b>: Single-zone deployment (one active zone).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3azones</para>
        /// </summary>
        [NameInMap("TopologyType")]
        [Validation(Required=false)]
        public string TopologyType { get; set; }

        /// <summary>
        /// <para>The subscription duration when the billing method is subscription. You can specify a duration in months or years.</para>
        /// <remarks>
        /// <para>If Period is set to Year, valid values are 1, 2, and 3.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("UsedTime")]
        [Validation(Required=false)]
        public int? UsedTime { get; set; }

        /// <summary>
        /// <para>The VPC ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-*****</para>
        /// </summary>
        [NameInMap("VPCId")]
        [Validation(Required=false)]
        public string VPCId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-*********</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The zone ID of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-a</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
