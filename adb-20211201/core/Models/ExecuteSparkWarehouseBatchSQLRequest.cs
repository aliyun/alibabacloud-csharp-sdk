// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ExecuteSparkWarehouseBatchSQLRequest : TeaModel {
        /// <summary>
        /// <para>The client type specified by the customer for the submission. It can be any valid English string, such as Aliyun Dataworks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dataworks。</para>
        /// </summary>
        [NameInMap("Agency")]
        [Validation(Required=false)]
        public string Agency { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-bp11q28kvl688****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The maximum amount of sampled data to be written to OSS. Unit: MB. Default value: 4096. Because the size of compressed files is difficult to estimate accurately, the actual amount of data written to OSS will be less than the configured value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4096</para>
        /// </summary>
        [NameInMap("ExecuteResultLimit")]
        [Validation(Required=false)]
        public long? ExecuteResultLimit { get; set; }

        /// <summary>
        /// <para>The maximum allowed execution duration. Unit: seconds. If a batch of SQL statements fails to be executed successfully for a long time after submission, it is marked as a timeout failure. Default value: 360000, which is equivalent to 100 hours.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600000</para>
        /// </summary>
        [NameInMap("ExecuteTimeLimitInSeconds")]
        [Validation(Required=false)]
        public long? ExecuteTimeLimitInSeconds { get; set; }

        /// <summary>
        /// <para>The SQL statements to be executed in batches. Separate multiple SQL statements with semicolons (;). The execution engine executes these SQL statements sequentially in the same session.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE TABLE user(id INT, name STRING);
        /// INSERT INTO t VALUE(1, &quot;Bob&quot;);
        /// SELECT * FROM t;</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The resource group name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ResourceGroupName")]
        [Validation(Required=false)]
        public string ResourceGroupName { get; set; }

        /// <summary>
        /// <para>The additional runtime parameters for SQL execution. The input must be a JSON string.</para>
        /// <para>You can specify all runtime SQL configurations documented in the official Apache Spark documentation.</para>
        /// <para>This parameter also includes control parameters for the current API to control the behavior of writing data to OSS. The descriptions are as follows:</para>
        /// <para>‒ <c>spark.adb.sqlOutputFormat</c>: the file format of the data written to OSS. Default value: <c>CSV</c>. Valid values: <c>CSV</c> and <c>JSON</c>.</para>
        /// <para>‒ <c>spark.adb.sqlOutputPartitions</c>: the number of partitions for the SQL results written to OSS. Default value: 1.</para>
        /// <para>‒ <c>spark.adb.sqlOutputLocation</c>: the OSS path to which the data is written. The sampled SQL execution results are written to this path. If this parameter is left empty, the sampled SQL execution results are not written to OSS.</para>
        /// <para>‒ <c>spark.adb.sqlIgnorePersistError</c>: specifies whether to ignore errors that occur when writing sampled results. Default value: <c>false</c>. If this parameter is set to <c>true</c>, the execution process is not interrupted when the SQL statement is executed successfully but the sampled results fail to be written to OSS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///  &quot;OSSURL&quot;: &quot;oss://testBucketname/&quot;
        /// }</para>
        /// </summary>
        [NameInMap("RuntimeConfig")]
        [Validation(Required=false)]
        public string RuntimeConfig { get; set; }

        /// <summary>
        /// <para>The database name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>adb_demo</para>
        /// </summary>
        [NameInMap("Schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

    }

}
