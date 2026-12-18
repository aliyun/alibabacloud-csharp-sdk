// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class DescribeInitializationStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of initial full data synchronization.</para>
        /// </summary>
        [NameInMap("DataInitializationDetails")]
        [Validation(Required=false)]
        public List<DescribeInitializationStatusResponseBodyDataInitializationDetails> DataInitializationDetails { get; set; }
        public class DescribeInitializationStatusResponseBodyDataInitializationDetails : TeaModel {
            /// <summary>
            /// <para>The name of the database to which the synchronized object in the destination instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DestinationOwnerDBName")]
            [Validation(Required=false)]
            public string DestinationOwnerDBName { get; set; }

            /// <summary>
            /// <para>The error message returned if initial full data synchronization fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>java.lang.NumberFormatException: For input string: &quot;&quot;</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The number of rows that have been synchronized.</para>
            /// <remarks>
            /// <para>This parameter indicates the actual total number of synchronized rows. The value of the <b>TotalRowNum</b> parameter is obtained from the system tables of the source database before synchronization starts. Due to the time difference during synchronization, the values of the two parameters may differ.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>9993</para>
            /// </summary>
            [NameInMap("FinishRowNum")]
            [Validation(Required=false)]
            public string FinishRowNum { get; set; }

            /// <summary>
            /// <para>The name of the database to which the synchronized object in the source instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("SourceOwnerDBName")]
            [Validation(Required=false)]
            public string SourceOwnerDBName { get; set; }

            /// <summary>
            /// <para>The status of initial full data synchronization. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NotStarted</b>: Not started.</description></item>
            /// <item><description><b>Migrating</b>: Initializing.</description></item>
            /// <item><description><b>Failed</b>: Initialization failed.</description></item>
            /// <item><description><b>Finished</b>: Initialization completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Finished</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The table name of the synchronized object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

            /// <summary>
            /// <para>The total number of rows to be synchronized.</para>
            /// <remarks>
            /// <para>The value of this parameter is obtained from the system tables of the source database before synchronization starts. The <b>FinishRowNum</b> parameter indicates the actual total number of synchronized rows. Due to the time difference during synchronization, the values of the two parameters may differ.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>9981</para>
            /// </summary>
            [NameInMap("TotalRowNum")]
            [Validation(Required=false)]
            public string TotalRowNum { get; set; }

            /// <summary>
            /// <para>The time consumed for the full data initialization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0</para>
            /// </summary>
            [NameInMap("UsedTime")]
            [Validation(Required=false)]
            public string UsedTime { get; set; }

        }

        /// <summary>
        /// <para>The details of incremental data synchronization.</para>
        /// <remarks>
        /// <para>This parameter collection and its included response parameters will be deprecated soon.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("DataSynchronizationDetails")]
        [Validation(Required=false)]
        public List<DescribeInitializationStatusResponseBodyDataSynchronizationDetails> DataSynchronizationDetails { get; set; }
        public class DescribeInitializationStatusResponseBodyDataSynchronizationDetails : TeaModel {
            /// <summary>
            /// <para>The name of the database to which the synchronized object in the destination instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DestinationOwnerDBName")]
            [Validation(Required=false)]
            public string DestinationOwnerDBName { get; set; }

            /// <summary>
            /// <para>The error message returned if incremental data synchronization fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The task has failed for too long and cannot be recovered</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The name of the database to which the synchronized object in the source instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("SourceOwnerDBName")]
            [Validation(Required=false)]
            public string SourceOwnerDBName { get; set; }

            /// <summary>
            /// <para>The status of incremental data synchronization. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NotStarted</b>: Not started.</description></item>
            /// <item><description><b>Migrating</b>: Synchronizing.</description></item>
            /// <item><description><b>Failed</b>: Synchronization failed.</description></item>
            /// <item><description><b>Finished</b>: Synchronization completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Migrating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The table name of the synchronized object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

        }

        /// <summary>
        /// <para>The error code returned if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InternalError</para>
        /// </summary>
        [NameInMap("ErrCode")]
        [Validation(Required=false)]
        public string ErrCode { get; set; }

        /// <summary>
        /// <para>The error message returned if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The request processing has failed due to some unknown error.</para>
        /// </summary>
        [NameInMap("ErrMessage")]
        [Validation(Required=false)]
        public string ErrMessage { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>150DECD9-13FF-4929-A5DE-855BE9CC****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of initial schema synchronization.</para>
        /// </summary>
        [NameInMap("StructureInitializationDetails")]
        [Validation(Required=false)]
        public List<DescribeInitializationStatusResponseBodyStructureInitializationDetails> StructureInitializationDetails { get; set; }
        public class DescribeInitializationStatusResponseBodyStructureInitializationDetails : TeaModel {
            /// <summary>
            /// <para>The constraints corresponding to the synchronized object, such as indexes and foreign keys.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>ObjectType</b> is set to <b>Table</b> and the synchronized object has constraints.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("Constraints")]
            [Validation(Required=false)]
            public List<DescribeInitializationStatusResponseBodyStructureInitializationDetailsConstraints> Constraints { get; set; }
            public class DescribeInitializationStatusResponseBodyStructureInitializationDetailsConstraints : TeaModel {
                /// <summary>
                /// <para>The name of the database to which the synchronized object in the destination instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dtstestdata</para>
                /// </summary>
                [NameInMap("DestinationOwnerDBName")]
                [Validation(Required=false)]
                public string DestinationOwnerDBName { get; set; }

                /// <summary>
                /// <para>The error message returned if the constraint creation fails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DTS-1020042 Execute sql error sql: ERROR: type &quot;geometry&quot; does not exist</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The schema syntax definition for creating the constraint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CREATE SEQUENCE &quot;public&quot;.&quot;collections_id_seq&quot;   MINVALUE 1   MAXVALUE 9223372036854775807   START 249   INCREMENT BY 1 ;</para>
                /// </summary>
                [NameInMap("ObjectDefinition")]
                [Validation(Required=false)]
                public string ObjectDefinition { get; set; }

                /// <summary>
                /// <para>The name of the synchronized object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer</para>
                /// </summary>
                [NameInMap("ObjectName")]
                [Validation(Required=false)]
                public string ObjectName { get; set; }

                /// <summary>
                /// <para>The type of the synchronized object. The value is fixed as <b>Table</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Table</para>
                /// </summary>
                [NameInMap("ObjectType")]
                [Validation(Required=false)]
                public string ObjectType { get; set; }

                /// <summary>
                /// <para>The name of the database to which the synchronized object in the source instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dtstestdata</para>
                /// </summary>
                [NameInMap("SourceOwnerDBName")]
                [Validation(Required=false)]
                public string SourceOwnerDBName { get; set; }

                /// <summary>
                /// <para>The creation status of the constraint. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>NotStarted</b>: Not started.</description></item>
                /// <item><description><b>Migrating</b>: Creating.</description></item>
                /// <item><description><b>Failed</b>: Creation failed.</description></item>
                /// <item><description><b>Finished</b>: Creation completed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Finished</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The name of the database to which the synchronized object in the destination instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("DestinationOwnerDBName")]
            [Validation(Required=false)]
            public string DestinationOwnerDBName { get; set; }

            /// <summary>
            /// <para>The error message returned if initial schema synchronization fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DTS-1020042 Execute sql error sql: Table &quot;customer&quot; already exists</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The schema syntax definition of the synchronized object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CREATE TABLE <c>dtstestdata</c>.<c>customer</c> (\n<c>customer_id</c>  int(10) unsigned   auto_increment  COMMENT &quot;&quot;   NOT NULL   , \n<c>customer_title</c>  varchar(100)  CHARSET <c>utf8</c> COLLATE <c>utf8_general_ci</c>    COMMENT &quot;&quot;   NOT NULL   , \n<c>customer_company1216</c>  varchar(40)  CHARSET <c>utf8</c> COLLATE <c>utf8_general_ci</c>    COMMENT &quot;&quot;   NOT NULL   , \n<c>submission_date1216</c>  date     COMMENT &quot;&quot;   NULL   \n, PRIMARY KEY (<c>customer_id</c>)) engine=InnoDB AUTO_INCREMENT=200001 DEFAULT CHARSET=<c>utf8</c> DEFAULT COLLATE <c>utf8_general_ci</c> ROW_FORMAT= Dynamic comment = &quot;&quot; ;\n</para>
            /// </summary>
            [NameInMap("ObjectDefinition")]
            [Validation(Required=false)]
            public string ObjectDefinition { get; set; }

            /// <summary>
            /// <para>The name of the synchronized object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("ObjectName")]
            [Validation(Required=false)]
            public string ObjectName { get; set; }

            /// <summary>
            /// <para>The type of the synchronized object. Valid values:
            /// <b>Table</b> (table), <b>Constraint</b> (constraint), <b>Index</b> (index), <b>View</b> (view), <b>Materialize View</b> (materialized view), <b>Type</b> (custom type), <b>Synonym</b> (synonym), <b>Trigger</b> (trigger), <b>Function</b> (function), <b>Procedure</b> (stored procedure), <b>Package</b> (package), <b>Default</b> (default value), <b>Rule</b> (rule), <b>PlanGuide</b> (execution plan), and <b>Sequence</b> (sequence).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Table</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

            /// <summary>
            /// <para>The name of the database to which the synchronized object in the source instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dtstestdata</para>
            /// </summary>
            [NameInMap("SourceOwnerDBName")]
            [Validation(Required=false)]
            public string SourceOwnerDBName { get; set; }

            /// <summary>
            /// <para>The status of initial schema synchronization. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NotStarted</b>: Not started.</description></item>
            /// <item><description><b>Migrating</b>: Initializing.</description></item>
            /// <item><description><b>Failed</b>: Initialization failed.</description></item>
            /// <item><description><b>Finished</b>: Initialization completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Finished</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
