// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class S3IngestionConfigurationSource : TeaModel {
        /// <summary>
        /// <para>The advanced parameter settings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;: &quot;value&quot;}</para>
        /// </summary>
        [NameInMap("advancedParameters")]
        [Validation(Required=false)]
        public Dictionary<string, object> AdvancedParameters { get; set; }

        /// <summary>
        /// <para>aws access key</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AKIxxxxxxxxxxYJE</para>
        /// </summary>
        [NameInMap("awsAccessKey")]
        [Validation(Required=false)]
        public string AwsAccessKey { get; set; }

        /// <summary>
        /// <para>aws access key secret</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123xxxxxxxxxxfjf</para>
        /// </summary>
        [NameInMap("awsAccessKeySecret")]
        [Validation(Required=false)]
        public string AwsAccessKeySecret { get; set; }

        /// <summary>
        /// <para>s3 region</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ap-northeast-1</para>
        /// </summary>
        [NameInMap("awsRegion")]
        [Validation(Required=false)]
        public string AwsRegion { get; set; }

        /// <summary>
        /// <para>sqs queue url</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://sqs.ap-northeast-1.amazonaws.com/123456788/chifan">https://sqs.ap-northeast-1.amazonaws.com/123456788/chifan</a></para>
        /// </summary>
        [NameInMap("awsSQSQueueUrl")]
        [Validation(Required=false)]
        public string AwsSQSQueueUrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to use SQS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("awsUseSQS")]
        [Validation(Required=false)]
        public bool? AwsUseSQS { get; set; }

        /// <summary>
        /// <para>s3 bucket</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s3bucket</para>
        /// </summary>
        [NameInMap("bucket")]
        [Validation(Required=false)]
        public string Bucket { get; set; }

        /// <summary>
        /// <para>cloudFront endpoint</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtfsb7voqy76q.cloudfront.net</para>
        /// </summary>
        [NameInMap("cloudFrontEndpoint")]
        [Validation(Required=false)]
        public string CloudFrontEndpoint { get; set; }

        /// <summary>
        /// <para>token</para>
        /// 
        /// <b>Example:</b>
        /// <para>@test-s3-access/ABS</para>
        /// </summary>
        [NameInMap("cloudFrontToken")]
        [Validation(Required=false)]
        public string CloudFrontToken { get; set; }

        /// <summary>
        /// <para>The compression type. Valid values: none, snappy, and gzip.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>none</para>
        /// </summary>
        [NameInMap("compressionCodec")]
        [Validation(Required=false)]
        public string CompressionCodec { get; set; }

        /// <summary>
        /// <para>The encoding type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UTF-8</para>
        /// </summary>
        [NameInMap("encoding")]
        [Validation(Required=false)]
        public string Encoding { get; set; }

        /// <summary>
        /// <para>The files modified before a specific time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714360481</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>s3 endpoint</para>
        /// 
        /// <b>Example:</b>
        /// <para>s3.us-east-1.amazonaws.com</para>
        /// </summary>
        [NameInMap("endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>The format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;: &quot;line&quot;}</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public Dictionary<string, object> Format { get; set; }

        /// <summary>
        /// <para>The interval for checking new files.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30m</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public string Interval { get; set; }

        /// <summary>
        /// <para>The regex filter for file paths.</para>
        /// 
        /// <b>Example:</b>
        /// <para>.*</para>
        /// </summary>
        [NameInMap("pattern")]
        [Validation(Required=false)]
        public string Pattern { get; set; }

        /// <summary>
        /// <para>The prefix filter for file paths.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prefix</para>
        /// </summary>
        [NameInMap("prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>The ID of the write processor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ingest-processor-1756802123-953901</para>
        /// </summary>
        [NameInMap("processorId")]
        [Validation(Required=false)]
        public string ProcessorId { get; set; }

        /// <summary>
        /// <para>The files modified after a specific time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1714274081</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>Specifies whether contextual browsing is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("tagPackId")]
        [Validation(Required=false)]
        public bool? TagPackId { get; set; }

        /// <summary>
        /// <para>The time field to extract.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b>time</b></para>
        /// </summary>
        [NameInMap("timeField")]
        [Validation(Required=false)]
        public string TimeField { get; set; }

        /// <summary>
        /// <para>The format of the time field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yyyy-MM-dd HH:mm:ss</para>
        /// </summary>
        [NameInMap("timeFormat")]
        [Validation(Required=false)]
        public string TimeFormat { get; set; }

        /// <summary>
        /// <para>The regex used to extract the time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[0-9]{0,2}/[0-9a-zA-Z]+/[0-9:,]+</para>
        /// </summary>
        [NameInMap("timePattern")]
        [Validation(Required=false)]
        public string TimePattern { get; set; }

        /// <summary>
        /// <para>The partition of the time field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GMT+08:00</para>
        /// </summary>
        [NameInMap("timeZone")]
        [Validation(Required=false)]
        public string TimeZone { get; set; }

        /// <summary>
        /// <para>Specifies whether to use only SQS to fetch new files.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("useAwsSQSOnly")]
        [Validation(Required=false)]
        public bool? UseAwsSQSOnly { get; set; }

        /// <summary>
        /// <para>Specifies whether to use CloudFront.</para>
        /// </summary>
        [NameInMap("useCloudFront")]
        [Validation(Required=false)]
        public bool? UseCloudFront { get; set; }

    }

}
