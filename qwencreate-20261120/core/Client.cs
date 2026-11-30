// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenCreate20261120.Models;

namespace AlibabaCloud.SDK.QwenCreate20261120
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "QwenCreate";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwencreate", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
        }


        public string GetEndpoint(string productId, string regionId, string endpointRule, string network, string suffix, Dictionary<string, string> endpointMap, string endpoint)
        {
            if (!AlibabaCloud.TeaUtil.Common.Empty(endpoint))
            {
                return endpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(endpointMap) && !AlibabaCloud.TeaUtil.Common.Empty(endpointMap.Get(regionId)))
            {
                return endpointMap.Get(regionId);
            }
            return AlibabaCloud.EndpointUtil.Common.GetEndpointRules(productId, regionId, endpointRule, network, suffix);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the Qwen Creation API service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Activates the pay-as-you-go Qwen Creation API service for the current Alibaba Cloud account or queries the activation status of the current request. Authorized RAM users activate the service for their parent Alibaba Cloud accounts. The service becomes available after ACTIVE is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ActivateQwenCreateApiRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ActivateQwenCreateApiResponse
        /// </returns>
        public ActivateQwenCreateApiResponse ActivateQwenCreateApiWithOptions(ActivateQwenCreateApiRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ActivateQwenCreateApi",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/service/activate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ActivateQwenCreateApiResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the Qwen Creation API service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Activates the pay-as-you-go Qwen Creation API service for the current Alibaba Cloud account or queries the activation status of the current request. Authorized RAM users activate the service for their parent Alibaba Cloud accounts. The service becomes available after ACTIVE is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ActivateQwenCreateApiRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ActivateQwenCreateApiResponse
        /// </returns>
        public async Task<ActivateQwenCreateApiResponse> ActivateQwenCreateApiWithOptionsAsync(ActivateQwenCreateApiRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ActivateQwenCreateApi",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/service/activate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ActivateQwenCreateApiResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the Qwen Creation API service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Activates the pay-as-you-go Qwen Creation API service for the current Alibaba Cloud account or queries the activation status of the current request. Authorized RAM users activate the service for their parent Alibaba Cloud accounts. The service becomes available after ACTIVE is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ActivateQwenCreateApiRequest
        /// </param>
        /// 
        /// <returns>
        /// ActivateQwenCreateApiResponse
        /// </returns>
        public ActivateQwenCreateApiResponse ActivateQwenCreateApi(ActivateQwenCreateApiRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ActivateQwenCreateApiWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the Qwen Creation API service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Activates the pay-as-you-go Qwen Creation API service for the current Alibaba Cloud account or queries the activation status of the current request. Authorized RAM users activate the service for their parent Alibaba Cloud accounts. The service becomes available after ACTIVE is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ActivateQwenCreateApiRequest
        /// </param>
        /// 
        /// <returns>
        /// ActivateQwenCreateApiResponse
        /// </returns>
        public async Task<ActivateQwenCreateApiResponse> ActivateQwenCreateApiAsync(ActivateQwenCreateApiRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ActivateQwenCreateApiWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a video generation task by submitting a JSON body through a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instances of the account. Use the returned taskId to query the progress and results. For accepted tasks that fail during preparation, refer to data.code and data.message for the cause of failure.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public CreateVideoTaskResponse CreateVideoTaskWithOptions(CreateVideoTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                body["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                body["parameters"] = request.Parameters;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVideoTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/video/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVideoTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a video generation task by submitting a JSON body through a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instances of the account. Use the returned taskId to query the progress and results. For accepted tasks that fail during preparation, refer to data.code and data.message for the cause of failure.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public async Task<CreateVideoTaskResponse> CreateVideoTaskWithOptionsAsync(CreateVideoTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                body["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                body["parameters"] = request.Parameters;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVideoTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/video/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVideoTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a video generation task by submitting a JSON body through a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instances of the account. Use the returned taskId to query the progress and results. For accepted tasks that fail during preparation, refer to data.code and data.message for the cause of failure.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public CreateVideoTaskResponse CreateVideoTask(CreateVideoTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateVideoTaskWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a video generation task by submitting a JSON body through a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instances of the account. Use the returned taskId to query the progress and results. For accepted tasks that fail during preparation, refer to data.code and data.message for the cause of failure.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public async Task<CreateVideoTaskResponse> CreateVideoTaskAsync(CreateVideoTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateVideoTaskWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a viral video replication task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a viral video replication task by submitting a JSON payload in a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instance of the Alibaba Cloud account. After the task is created, use the taskId to call GetGenerationTask. If task preparation fails, the response may still return HTTP 200 and a top-level OK status. Check data.taskStatus, data.code, and data.message for details. Each submission generates a unique task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateViralReplicaTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateViralReplicaTaskResponse
        /// </returns>
        public CreateViralReplicaTaskResponse CreateViralReplicaTaskWithOptions(CreateViralReplicaTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                body["parameters"] = request.Parameters;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateViralReplicaTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/replica/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateViralReplicaTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a viral video replication task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a viral video replication task by submitting a JSON payload in a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instance of the Alibaba Cloud account. After the task is created, use the taskId to call GetGenerationTask. If task preparation fails, the response may still return HTTP 200 and a top-level OK status. Check data.taskStatus, data.code, and data.message for details. Each submission generates a unique task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateViralReplicaTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateViralReplicaTaskResponse
        /// </returns>
        public async Task<CreateViralReplicaTaskResponse> CreateViralReplicaTaskWithOptionsAsync(CreateViralReplicaTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                body["parameters"] = request.Parameters;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateViralReplicaTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/replica/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateViralReplicaTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a viral video replication task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a viral video replication task by submitting a JSON payload in a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instance of the Alibaba Cloud account. After the task is created, use the taskId to call GetGenerationTask. If task preparation fails, the response may still return HTTP 200 and a top-level OK status. Check data.taskStatus, data.code, and data.message for details. Each submission generates a unique task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateViralReplicaTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateViralReplicaTaskResponse
        /// </returns>
        public CreateViralReplicaTaskResponse CreateViralReplicaTask(CreateViralReplicaTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateViralReplicaTaskWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a viral video replication task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a viral video replication task by submitting a JSON payload in a POST request. This operation supports calls from Alibaba Cloud accounts and RAM users. The task ownership is determined by the verified x-acs-account-id. Before creation, the system verifies the activated instance of the Alibaba Cloud account. After the task is created, use the taskId to call GetGenerationTask. If task preparation fails, the response may still return HTTP 200 and a top-level OK status. Check data.taskStatus, data.code, and data.message for details. Each submission generates a unique task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateViralReplicaTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateViralReplicaTaskResponse
        /// </returns>
        public async Task<CreateViralReplicaTaskResponse> CreateViralReplicaTaskAsync(CreateViralReplicaTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateViralReplicaTaskWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a production task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries video generation or viral video replica tasks under the current Alibaba Cloud account by using the taskId returned by the create operation. This operation supports both the Alibaba Cloud account and RAM users. It uses a GET request without a body, and the taskId is passed once as a query parameter. If the task is not found, HTTP 404 and TaskNotFound are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetGenerationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGenerationTaskResponse
        /// </returns>
        public GetGenerationTaskResponse GetGenerationTaskWithOptions(GetGenerationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["taskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGenerationTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/task/query",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGenerationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a production task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries video generation or viral video replica tasks under the current Alibaba Cloud account by using the taskId returned by the create operation. This operation supports both the Alibaba Cloud account and RAM users. It uses a GET request without a body, and the taskId is passed once as a query parameter. If the task is not found, HTTP 404 and TaskNotFound are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetGenerationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGenerationTaskResponse
        /// </returns>
        public async Task<GetGenerationTaskResponse> GetGenerationTaskWithOptionsAsync(GetGenerationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["taskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGenerationTask",
                Version = "2026-11-20",
                Protocol = "HTTPS",
                Pathname = "/qwensuitecre/v1/task/query",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGenerationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a production task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries video generation or viral video replica tasks under the current Alibaba Cloud account by using the taskId returned by the create operation. This operation supports both the Alibaba Cloud account and RAM users. It uses a GET request without a body, and the taskId is passed once as a query parameter. If the task is not found, HTTP 404 and TaskNotFound are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetGenerationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGenerationTaskResponse
        /// </returns>
        public GetGenerationTaskResponse GetGenerationTask(GetGenerationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetGenerationTaskWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a production task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries video generation or viral video replica tasks under the current Alibaba Cloud account by using the taskId returned by the create operation. This operation supports both the Alibaba Cloud account and RAM users. It uses a GET request without a body, and the taskId is passed once as a query parameter. If the task is not found, HTTP 404 and TaskNotFound are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetGenerationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGenerationTaskResponse
        /// </returns>
        public async Task<GetGenerationTaskResponse> GetGenerationTaskAsync(GetGenerationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetGenerationTaskWithOptionsAsync(request, headers, runtime);
        }

    }
}
