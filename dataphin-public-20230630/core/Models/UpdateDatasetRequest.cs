// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDatasetRequest : TeaModel {
        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>The project ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7273382541481536</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The update struct.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UpdateCommand")]
        [Validation(Required=false)]
        public UpdateDatasetRequestUpdateCommand UpdateCommand { get; set; }
        public class UpdateDatasetRequestUpdateCommand : TeaModel {
            /// <summary>
            /// <para>The API information for online datasets.</para>
            /// </summary>
            [NameInMap("ApiInfo")]
            [Validation(Required=false)]
            public UpdateDatasetRequestUpdateCommandApiInfo ApiInfo { get; set; }
            public class UpdateDatasetRequestUpdateCommandApiInfo : TeaModel {
                /// <summary>
                /// <para>The execution timeout period in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("ExecTimeout")]
                [Validation(Required=false)]
                public int? ExecTimeout { get; set; }

                /// <summary>
                /// <para>The execution mode. Valid values: 1: Synchronous, 2: Asynchronous.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ExecuteMode")]
                [Validation(Required=false)]
                public int? ExecuteMode { get; set; }

                /// <summary>
                /// <para>The data service API group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>216</para>
                /// </summary>
                [NameInMap("OsApiGroup")]
                [Validation(Required=false)]
                public int? OsApiGroup { get; set; }

                /// <summary>
                /// <para>The data service project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>61</para>
                /// </summary>
                [NameInMap("OsProject")]
                [Validation(Required=false)]
                public int? OsProject { get; set; }

                /// <summary>
                /// <para>The protocol type. Valid values: 1: HTTPS, 2: HTTP, 3: HTTP and HTTPS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public int? Protocol { get; set; }

                /// <summary>
                /// <para>The request method. Valid values: 1: GET, 2: LIST.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("RequestMethod")]
                [Validation(Required=false)]
                public int? RequestMethod { get; set; }

                /// <summary>
                /// <para>The list of request parameters.</para>
                /// </summary>
                [NameInMap("RequestParamList")]
                [Validation(Required=false)]
                public List<UpdateDatasetRequestUpdateCommandApiInfoRequestParamList> RequestParamList { get; set; }
                public class UpdateDatasetRequestUpdateCommandApiInfoRequestParamList : TeaModel {
                    /// <summary>
                    /// <para>The default value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>default</para>
                    /// </summary>
                    [NameInMap("DefaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test value</para>
                    /// </summary>
                    [NameInMap("Descr")]
                    [Validation(Required=false)]
                    public string Descr { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the parameter is a URL parameter.</para>
                    /// </summary>
                    [NameInMap("IsUrl")]
                    [Validation(Required=false)]
                    public bool? IsUrl { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Must")]
                    [Validation(Required=false)]
                    public bool? Must { get; set; }

                    /// <summary>
                    /// <para>The name of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("ParamName")]
                    [Validation(Required=false)]
                    public string ParamName { get; set; }

                    /// <summary>
                    /// <para>The type of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>STRING</para>
                    /// </summary>
                    [NameInMap("ParamType")]
                    [Validation(Required=false)]
                    public string ParamType { get; set; }

                    /// <summary>
                    /// <para>The sample value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("Sample")]
                    [Validation(Required=false)]
                    public string Sample { get; set; }

                }

                /// <summary>
                /// <para>The list of response parameters.</para>
                /// </summary>
                [NameInMap("ResponseParamList")]
                [Validation(Required=false)]
                public List<UpdateDatasetRequestUpdateCommandApiInfoResponseParamList> ResponseParamList { get; set; }
                public class UpdateDatasetRequestUpdateCommandApiInfoResponseParamList : TeaModel {
                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test value</para>
                    /// </summary>
                    [NameInMap("Descr")]
                    [Validation(Required=false)]
                    public string Descr { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the parameter is a URL parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsUrl")]
                    [Validation(Required=false)]
                    public bool? IsUrl { get; set; }

                    /// <summary>
                    /// <para>The name of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("ParamName")]
                    [Validation(Required=false)]
                    public string ParamName { get; set; }

                    /// <summary>
                    /// <para>The type of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>STRING</para>
                    /// </summary>
                    [NameInMap("ParamType")]
                    [Validation(Required=false)]
                    public string ParamType { get; set; }

                    /// <summary>
                    /// <para>The sample value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("Sample")]
                    [Validation(Required=false)]
                    public string Sample { get; set; }

                }

                /// <summary>
                /// <para>The timeout period in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("Timeout")]
                [Validation(Required=false)]
                public int? Timeout { get; set; }

            }

            /// <summary>
            /// <para>The content type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GENERAL</para>
            /// </summary>
            [NameInMap("ContentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <summary>
            /// <para>The subject domain ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>78201</para>
            /// </summary>
            [NameInMap("DataCellId")]
            [Validation(Required=false)]
            public string DataCellId { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test dataset</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The file ID used during creation.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7261110566632832</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public string FileId { get; set; }

            /// <summary>
            /// <para>The dataset ID, which is the business primary key.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7280832407583104</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The metastore type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>POSTGRESQL</para>
            /// </summary>
            [NameInMap("MetadataStorageType")]
            [Validation(Required=false)]
            public string MetadataStorageType { get; set; }

            /// <summary>
            /// <para>The dataset name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>audio_dataset</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of owner IDs. Separate multiple IDs with commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300001391</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The dataset scenarios. Valid values: <c>OFFLINE</c> (offline, default) and <c>REALTIME</c> (real-time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>OFFLINE</para>
            /// </summary>
            [NameInMap("Scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The storage type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("StorageType")]
            [Validation(Required=false)]
            public string StorageType { get; set; }

            /// <summary>
            /// <para>The dataset type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HYBRID</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>V1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The dataset version configuration.</para>
            /// </summary>
            [NameInMap("VersionConfig")]
            [Validation(Required=false)]
            public UpdateDatasetRequestUpdateCommandVersionConfig VersionConfig { get; set; }
            public class UpdateDatasetRequestUpdateCommandVersionConfig : TeaModel {
                /// <summary>
                /// <para>The file storage configuration.</para>
                /// </summary>
                [NameInMap("FileStorageConfig")]
                [Validation(Required=false)]
                public UpdateDatasetRequestUpdateCommandVersionConfigFileStorageConfig FileStorageConfig { get; set; }
                public class UpdateDatasetRequestUpdateCommandVersionConfigFileStorageConfig : TeaModel {
                    /// <summary>
                    /// <para><b>The data source ID.</b></para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7445343860022804608</para>
                    /// </summary>
                    [NameInMap("DataSourceId")]
                    [Validation(Required=false)]
                    public string DataSourceId { get; set; }

                    /// <summary>
                    /// <para>The data source name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Test data source</para>
                    /// </summary>
                    [NameInMap("DataSourceName")]
                    [Validation(Required=false)]
                    public string DataSourceName { get; set; }

                    /// <summary>
                    /// <para>The development path. This parameter is not required for basic projects.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HTML body extraction/test423/</para>
                    /// </summary>
                    [NameInMap("DevPath")]
                    [Validation(Required=false)]
                    public string DevPath { get; set; }

                    /// <summary>
                    /// <para>The mount path.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/var/run/openresty/cache/corp</para>
                    /// </summary>
                    [NameInMap("MountPath")]
                    [Validation(Required=false)]
                    public string MountPath { get; set; }

                    /// <summary>
                    /// <para>The production path.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HTML body extraction/test423/</para>
                    /// </summary>
                    [NameInMap("ProdPath")]
                    [Validation(Required=false)]
                    public string ProdPath { get; set; }

                }

                /// <summary>
                /// <para>The metastore configuration.</para>
                /// </summary>
                [NameInMap("MetadataStorageConfig")]
                [Validation(Required=false)]
                public UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfig MetadataStorageConfig { get; set; }
                public class UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfig : TeaModel {
                    /// <summary>
                    /// <para><b>The data source ID.</b></para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7429133693081710272</para>
                    /// </summary>
                    [NameInMap("DataSourceId")]
                    [Validation(Required=false)]
                    public string DataSourceId { get; set; }

                    /// <summary>
                    /// <para><b>The data source name.</b></para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Test data source</para>
                    /// </summary>
                    [NameInMap("DataSourceName")]
                    [Validation(Required=false)]
                    public string DataSourceName { get; set; }

                    /// <summary>
                    /// <para><b>The development database or schema.</b></para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HTML body extraction/test423/</para>
                    /// </summary>
                    [NameInMap("DevSchema")]
                    [Validation(Required=false)]
                    public string DevSchema { get; set; }

                    /// <summary>
                    /// <para>The metadata storage mode.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CREATE</para>
                    /// </summary>
                    [NameInMap("MetadataStorageMode")]
                    [Validation(Required=false)]
                    public string MetadataStorageMode { get; set; }

                    /// <summary>
                    /// <para><b>The metastore type.</b></para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MILVUS</para>
                    /// </summary>
                    [NameInMap("MetadataStorageType")]
                    [Validation(Required=false)]
                    public string MetadataStorageType { get; set; }

                    /// <summary>
                    /// <para><b>The production database or schema.</b></para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>HTML body extraction/test423/</para>
                    /// </summary>
                    [NameInMap("ProdSchema")]
                    [Validation(Required=false)]
                    public string ProdSchema { get; set; }

                    /// <summary>
                    /// <para><b>The table name.</b></para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>s_crm_all_plt_jala_shop</para>
                    /// </summary>
                    [NameInMap("TableName")]
                    [Validation(Required=false)]
                    public string TableName { get; set; }

                    /// <summary>
                    /// <para>The table schema.</para>
                    /// </summary>
                    [NameInMap("TableSchema")]
                    [Validation(Required=false)]
                    public UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchema TableSchema { get; set; }
                    public class UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchema : TeaModel {
                        /// <summary>
                        /// <para>The column list.</para>
                        /// </summary>
                        [NameInMap("Columns")]
                        [Validation(Required=false)]
                        public List<UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchemaColumns> Columns { get; set; }
                        public class UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchemaColumns : TeaModel {
                            /// <summary>
                            /// <para>The column description.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>primary key</para>
                            /// </summary>
                            [NameInMap("Comment")]
                            [Validation(Required=false)]
                            public string Comment { get; set; }

                            /// <summary>
                            /// <para><b>The array element subtype. This parameter is valid only when the type is ARRAY.</b></para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>INT64</para>
                            /// </summary>
                            [NameInMap("ElementType")]
                            [Validation(Required=false)]
                            public string ElementType { get; set; }

                            /// <summary>
                            /// <para>The maximum capacity of the array. This parameter is valid only when the type is ARRAY. Default value: 4096.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>250</para>
                            /// </summary>
                            [NameInMap("MaxCapacity")]
                            [Validation(Required=false)]
                            public int? MaxCapacity { get; set; }

                            /// <summary>
                            /// <para><b>The column name.</b></para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>id</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the column is a primary key.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Pk")]
                            [Validation(Required=false)]
                            public bool? Pk { get; set; }

                            /// <summary>
                            /// <para><b>The column type.</b></para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>int8</para>
                            /// </summary>
                            [NameInMap("Type")]
                            [Validation(Required=false)]
                            public string Type { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the column is a URL.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Url")]
                            [Validation(Required=false)]
                            public bool? Url { get; set; }

                            /// <summary>
                            /// <para>The vector index configuration.</para>
                            /// </summary>
                            [NameInMap("VectorIndexConfig")]
                            [Validation(Required=false)]
                            public UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchemaColumnsVectorIndexConfig VectorIndexConfig { get; set; }
                            public class UpdateDatasetRequestUpdateCommandVersionConfigMetadataStorageConfigTableSchemaColumnsVectorIndexConfig : TeaModel {
                                /// <summary>
                                /// <para>The embedding dimension.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>0</para>
                                /// </summary>
                                [NameInMap("Dimension")]
                                [Validation(Required=false)]
                                public long? Dimension { get; set; }

                                /// <summary>
                                /// <para>The embedding model.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>MultiModal-Embedding</para>
                                /// </summary>
                                [NameInMap("EmbeddingModel")]
                                [Validation(Required=false)]
                                public string EmbeddingModel { get; set; }

                                /// <summary>
                                /// <para>The index building parameters. Specify different parameters based on the index type. For example, specify {M:30, efConstruction:360} for HNSW and {nlist:128} for IVF_FLAT.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{&quot;test&quot;:&quot;test&quot;,&quot;test2&quot;:1}</para>
                                /// </summary>
                                [NameInMap("IndexParams")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> IndexParams { get; set; }

                                /// <summary>
                                /// <para>The index type. PostgreSQL supports IVFFlat and HNSW. Milvus supports all index types.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>AUTOINDEX</para>
                                /// </summary>
                                [NameInMap("IndexType")]
                                [Validation(Required=false)]
                                public string IndexType { get; set; }

                                /// <summary>
                                /// <para>The similarity type. Valid values: COSINE, L2, and IP. Default value: COSINE.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>COSINE</para>
                                /// </summary>
                                [NameInMap("SimilarityType")]
                                [Validation(Required=false)]
                                public string SimilarityType { get; set; }

                            }

                        }

                    }

                }

                /// <summary>
                /// <para>The real-time meta table configuration. This configuration takes effect only when the metadata storage type is STREAM_TABLE.</para>
                /// </summary>
                [NameInMap("RealtimeMetaTableConfig")]
                [Validation(Required=false)]
                public UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfig RealtimeMetaTableConfig { get; set; }
                public class UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfig : TeaModel {
                    /// <summary>
                    /// <para>The data source type of the meta table. Only KAFKA is supported in the current phase.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>KAFKA</para>
                    /// </summary>
                    [NameInMap("DatasourceType")]
                    [Validation(Required=false)]
                    public string DatasourceType { get; set; }

                    /// <summary>
                    /// <para>The meta table name.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Test meta table</para>
                    /// </summary>
                    [NameInMap("MetaTableName")]
                    [Validation(Required=false)]
                    public string MetaTableName { get; set; }

                    /// <summary>
                    /// <para>The ID of the project to which the meta table belongs. Cross-project access is supported.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7255013756724992</para>
                    /// </summary>
                    [NameInMap("ProjectId")]
                    [Validation(Required=false)]
                    public long? ProjectId { get; set; }

                    /// <summary>
                    /// <para>The table schema.</para>
                    /// </summary>
                    [NameInMap("TableSchema")]
                    [Validation(Required=false)]
                    public UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchema TableSchema { get; set; }
                    public class UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchema : TeaModel {
                        /// <summary>
                        /// <para><b>The column list.</b></para>
                        /// </summary>
                        [NameInMap("Columns")]
                        [Validation(Required=false)]
                        public List<UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchemaColumns> Columns { get; set; }
                        public class UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchemaColumns : TeaModel {
                            /// <summary>
                            /// <para>The column description.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>happen time</para>
                            /// </summary>
                            [NameInMap("Comment")]
                            [Validation(Required=false)]
                            public string Comment { get; set; }

                            /// <summary>
                            /// <para><b>The array element subtype. This parameter is valid only when the type is ARRAY.</b></para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>INT64</para>
                            /// </summary>
                            [NameInMap("ElementType")]
                            [Validation(Required=false)]
                            public string ElementType { get; set; }

                            /// <summary>
                            /// <para><b>The maximum capacity of the array. This parameter takes effect only when type is set to ARRAY. Default value: 4096.</b></para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>10</para>
                            /// </summary>
                            [NameInMap("MaxCapacity")]
                            [Validation(Required=false)]
                            public int? MaxCapacity { get; set; }

                            /// <summary>
                            /// <para><b>The column name.</b></para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>happen_time</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the column is a primary key.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Pk")]
                            [Validation(Required=false)]
                            public bool? Pk { get; set; }

                            /// <summary>
                            /// <para><b>The column type.</b></para>
                            /// <para>This parameter is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>date</para>
                            /// </summary>
                            [NameInMap("Type")]
                            [Validation(Required=false)]
                            public string Type { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the column is a URL.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Url")]
                            [Validation(Required=false)]
                            public bool? Url { get; set; }

                            /// <summary>
                            /// <para>The vector index configuration. Configure this parameter when the field type is FLOAT_VECTOR, FLOAT16_VECTOR, or BFLOAT16_VECTOR to set the dimensions, index type, and similarity metric.</para>
                            /// </summary>
                            [NameInMap("VectorIndexConfig")]
                            [Validation(Required=false)]
                            public UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchemaColumnsVectorIndexConfig VectorIndexConfig { get; set; }
                            public class UpdateDatasetRequestUpdateCommandVersionConfigRealtimeMetaTableConfigTableSchemaColumnsVectorIndexConfig : TeaModel {
                                /// <summary>
                                /// <para>The embedding dimension.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>0</para>
                                /// </summary>
                                [NameInMap("Dimension")]
                                [Validation(Required=false)]
                                public long? Dimension { get; set; }

                                /// <summary>
                                /// <para>The embedding model.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>multimodal-embedding-v1</para>
                                /// </summary>
                                [NameInMap("EmbeddingModel")]
                                [Validation(Required=false)]
                                public string EmbeddingModel { get; set; }

                                /// <summary>
                                /// <para>The index building parameters. Specify different parameters based on the index type. For example, specify {M:30, efConstruction:360} for HNSW and {nlist:128} for IVF_FLAT.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>{&quot;test&quot;:&quot;test&quot;,&quot;test2&quot;:1}</para>
                                /// </summary>
                                [NameInMap("IndexParams")]
                                [Validation(Required=false)]
                                public Dictionary<string, object> IndexParams { get; set; }

                                /// <summary>
                                /// <para>The index type. PostgreSQL supports IVFFlat and HNSW. Milvus supports all index types.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>AUTOINDEX</para>
                                /// </summary>
                                [NameInMap("IndexType")]
                                [Validation(Required=false)]
                                public string IndexType { get; set; }

                                /// <summary>
                                /// <para>The similarity type. Valid values: COSINE, L2, and IP. Default value: COSINE.</para>
                                /// <para>This parameter is required.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>COSINE</para>
                                /// </summary>
                                [NameInMap("SimilarityType")]
                                [Validation(Required=false)]
                                public string SimilarityType { get; set; }

                            }

                        }

                    }

                }

                /// <summary>
                /// <para><b>The version description.</b></para>
                /// 
                /// <b>Example:</b>
                /// <para>Test dataset version</para>
                /// </summary>
                [NameInMap("VersionDescription")]
                [Validation(Required=false)]
                public string VersionDescription { get; set; }

            }

        }

    }

}
